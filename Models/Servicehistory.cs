using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// История обслуживания автомобилей
/// </summary>
public partial class Servicehistory
{
    public int Id { get; set; }

    public int Orderid { get; set; }

    public int Vehicleid { get; set; }

    public DateTime Servicedate { get; set; }

    public int? Servicetypeid { get; set; }

    public int? Masterid { get; set; }

    public decimal? Totalcost { get; set; }

    public string? Notes { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Master? Master { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Servicetype? Servicetype { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
