using System;
using System.Collections.Generic;

namespace SeduhPos.Models;

public partial class Transaction
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public int CashierId { get; set; }

    public DateTime TransactionDate { get; set; }

    public decimal Subtotal { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal ChangeAmount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual User Cashier { get; set; } = null!;

    public virtual ICollection<TransactionDetail> TransactionDetails { get; set; } = new List<TransactionDetail>();
}
