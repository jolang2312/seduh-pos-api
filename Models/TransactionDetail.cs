using System;
using System.Collections.Generic;

namespace SeduhPos.Models;

public partial class TransactionDetail
{
    public long Id { get; set; }

    public int TransactionId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Transaction Transaction { get; set; } = null!;
}
