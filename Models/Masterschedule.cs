using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Расписание мастеров для записи на конкретное время
/// </summary>
public partial class Masterschedule
{
    public int Id { get; set; }

    public int Masterid { get; set; }

    public DateTime Scheduleddate { get; set; }

    public TimeOnly Starttime { get; set; }

    public TimeOnly Endtime { get; set; }

    public int? Orderid { get; set; }

    public bool? Isavailable { get; set; }

    public string? Notes { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Master Master { get; set; } = null!;

    public virtual Order? Order { get; set; }
}
