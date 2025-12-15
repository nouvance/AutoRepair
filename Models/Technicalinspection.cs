using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Технические осмотры автомобилей (из диаграммы)
/// </summary>
public partial class Technicalinspection
{
    public int Id { get; set; }

    public int Requestid { get; set; }

    public int? Orderid { get; set; }

    public int? Masterid { get; set; }

    public DateTime Inspectiondate { get; set; }

    public string Inspectionresult { get; set; } = null!;

    public bool? Additionalproblemsfound { get; set; }

    public string? Status { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Additionalwork> Additionalworks { get; set; } = new List<Additionalwork>();

    public virtual Master? Master { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Request Request { get; set; } = null!;
}
