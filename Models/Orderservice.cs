using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Работы в заказе
/// </summary>
public partial class Orderservice
{
    public int Id { get; set; }

    public int Orderid { get; set; }

    public int Servicetypeid { get; set; }

    public int? Quantity { get; set; }

    public decimal? Unitprice { get; set; }

    public decimal? Totalprice { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Servicetype Servicetype { get; set; } = null!;
}
