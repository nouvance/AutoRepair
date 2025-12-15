using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Уведомления пользователей
/// </summary>
public partial class Notification
{
    public int Id { get; set; }

    public int Userid { get; set; }

    public int? Orderid { get; set; }

    public string Type { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public bool? Isread { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Order? Order { get; set; }

    public virtual User User { get; set; } = null!;
}
