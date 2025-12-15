using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Использованные запчасти в заказе
/// </summary>
public partial class Orderpart
{
    public int Id { get; set; }

    public int Orderid { get; set; }

    public int Partid { get; set; }

    public int Quantity { get; set; }

    public decimal Unitprice { get; set; }

    public decimal Totalprice { get; set; }

    public DateTime? Usedat { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Part Part { get; set; } = null!;
}
