using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Дополнительные работы, выявленные при осмотре (из диаграммы)
/// </summary>
public partial class Additionalwork
{
    public int Id { get; set; }

    public int Technicalinspectionid { get; set; }

    public int Servicetypeid { get; set; }

    public string Description { get; set; } = null!;

    public decimal? Estimatedprice { get; set; }

    public bool? Clientapproved { get; set; }

    public DateTime? Clientapprovaldate { get; set; }

    public bool? Requestupdated { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Servicetype Servicetype { get; set; } = null!;

    public virtual Technicalinspection Technicalinspection { get; set; } = null!;
}
