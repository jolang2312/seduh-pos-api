using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeduhPos.Models;
using System.Security.Claims;

namespace SeduhPos.Controllers
{
    [Route("api/transactions")]
    [ApiController]
    [Authorize]
    public class TransactionController(CashierDbContext _context) : Controller
    {
        [HttpPost]
        public IActionResult Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
            {
                return BadRequest(new { message = "Cart is empty", data = (object)null });
            }

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out var cashierId))
            {
                return Unauthorized(new { message = "Unauthorized", data = (object)null });
            }

         
            if (request.PaymentMethod != "CASH" && request.PaymentMethod != "QRIS" && request.PaymentMethod != "CARD")
            {
                return BadRequest(new { message = "Unknown payment method", data = (object)null });
            }

            decimal subtotal = 0;
            var transactionDetails = new List<TransactionDetail>();

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    return BadRequest(new { message = "Quantity must be at least 1", data = (object)null });
                }

                var product = _context.Products.FirstOrDefault(p => p.Id == item.ProductId && p.IsActive);
                if (product == null)
                {
                    return BadRequest(new { message = $"Product {item.ProductId} is not available", data = (object)null });
                }

                if (product.Stock < item.Quantity)
                {
                    return BadRequest(new { message = $"Not enough stock for {product.Name}", data = (object)null });
                }

               
                product.Stock -= item.Quantity;

                decimal lineTotal = product.Price * item.Quantity;
                subtotal += lineTotal;

                transactionDetails.Add(new TransactionDetail
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = item.Quantity,
                    LineTotal = lineTotal
                });
            }

           
            decimal taxAmount = Math.Round(subtotal * 0.10m);
            decimal totalAmount = subtotal + taxAmount;

            if (request.PaymentMethod == "CASH" && request.PaidAmount < totalAmount)
            {
                return BadRequest(new { message = "Paid amount is less than the total", data = (object)null });
            }

            decimal changeAmount = request.PaymentMethod == "CASH" ? request.PaidAmount - totalAmount : 0;

           
            var now = DateTime.UtcNow;
            string datePart = now.ToString("yyMMdd");
            string timePart = now.ToString("HHmm");
            string prefix = $"SDH-{datePart}-{timePart}-";

            var lastTransaction = _context.Transactions
                .Where(t => t.InvoiceNumber.StartsWith(prefix))
                .OrderByDescending(t => t.Id)
                .FirstOrDefault();

            int sequence = 1;
            if (lastTransaction != null && lastTransaction.InvoiceNumber.Length >= 3)
            {
                if (int.TryParse(lastTransaction.InvoiceNumber[^3..], out int lastSeq))
                {
                    sequence = lastSeq + 1;
                }
            }
            string invoiceNumber = $"{prefix}{sequence:D3}";

            var transaction = new Transaction
            {
                InvoiceNumber = invoiceNumber,
                CashierId = cashierId,
                TransactionDate = now,
                Subtotal = subtotal,
                TaxAmount = taxAmount,
                TotalAmount = totalAmount,
                PaidAmount = request.PaymentMethod == "CASH" ? request.PaidAmount : totalAmount,
                ChangeAmount = changeAmount,
                PaymentMethod = request.PaymentMethod,
                Status = "COMPLETED",
                TransactionDetails = transactionDetails
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            var cashier = _context.Users.FirstOrDefault(u => u.Id == cashierId);

            return Ok(new
            {
                message = "Success",
                data = new
                {
                    id = transaction.Id,
                    invoiceNumber = transaction.InvoiceNumber,
                    transactionDate = transaction.TransactionDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                    status = transaction.Status,
                    paymentMethod = transaction.PaymentMethod,
                    subtotal = transaction.Subtotal,
                    taxAmount = transaction.TaxAmount,
                    totalAmount = transaction.TotalAmount,
                    paidAmount = transaction.PaidAmount,
                    changeAmount = transaction.ChangeAmount,
                    cashier = new { id = cashier?.Id, fullName = cashier?.FullName, outlet = cashier?.Outlet },
                    items = transactionDetails.Select(td => new
                    {
                        productId = td.ProductId,
                        productName = td.ProductName,
                        unitPrice = td.UnitPrice,
                        quantity = td.Quantity,
                        lineTotal = td.LineTotal
                    })
                }
            });
        }

        [HttpGet]
        public IActionResult GetTransactions()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out var cashierId))
            {
                return Unauthorized(new { message = "Unauthorized", data = (object)null });
            }

            var transactions = _context.Transactions
                .Where(t => t.CashierId == cashierId)
                .OrderByDescending(t => t.TransactionDate)
                .Select(t => new
                {
                    id = t.Id,
                    invoiceNumber = t.InvoiceNumber,
                    transactionDate = t.TransactionDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                    totalAmount = t.TotalAmount,
                    paymentMethod = t.PaymentMethod,
                    status = t.Status,
                    itemCount = t.TransactionDetails.Sum(td => td.Quantity)
                })
                .ToList();

            return Ok(new { message = "Success", data = transactions });
        }

        [HttpGet("{id}")]
        public IActionResult GetTransactionDetail(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out var cashierId))
            {
                return Unauthorized(new { message = "Unauthorized", data = (object)null });
            }

            var transaction = _context.Transactions
                .Include(t => t.TransactionDetails)
                .FirstOrDefault(t => t.Id == id && t.CashierId == cashierId);

            if (transaction == null)
            {
                return NotFound(new { message = "Transaction not found", data = (object)null });
            }

            var cashier = _context.Users.FirstOrDefault(u => u.Id == cashierId);

            return Ok(new
            {
                message = "Success",
                data = new
                {
                    id = transaction.Id,
                    invoiceNumber = transaction.InvoiceNumber,
                    transactionDate = transaction.TransactionDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                    status = transaction.Status,
                    paymentMethod = transaction.PaymentMethod,
                    subtotal = transaction.Subtotal,
                    taxAmount = transaction.TaxAmount,
                    totalAmount = transaction.TotalAmount,
                    paidAmount = transaction.PaidAmount,
                    changeAmount = transaction.ChangeAmount,
                    cashier = new { id = cashier?.Id, fullName = cashier?.FullName, outlet = cashier?.Outlet },
                    items = transaction.TransactionDetails.Select(td => new
                    {
                        productId = td.ProductId,
                        productName = td.ProductName,
                        unitPrice = td.UnitPrice,
                        quantity = td.Quantity,
                        lineTotal = td.LineTotal
                    })
                }
            });
        }
    }

    public class CheckoutRequestDto
    {
        public List<CartItemDto> Items { get; set; }
        public string PaymentMethod { get; set; }
        public decimal PaidAmount { get; set; }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}