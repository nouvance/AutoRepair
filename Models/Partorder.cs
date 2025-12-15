using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Заказы на пополнение склада
/// </summary>
public partial class Partorder
{
    public int Id { get; set; }

    public int Partid { get; set; }

    public int Quantity { get; set; }

    public decimal? Unitprice { get; set; }

    public string? Status { get; set; }

    public DateTime? Orderedat { get; set; }

    public DateTime? Receivedat { get; set; }

    public string? Supplier { get; set; }

    public string? Notes { get; set; }

    public virtual Part Part { get; set; } = null!;
}
