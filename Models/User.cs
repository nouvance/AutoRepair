using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Пользователи системы (клиенты, администраторы, мастера)
/// </summary>
public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Passwordhash { get; set; } = null!;

    public string Fullname { get; set; } = null!;

    public string? Phone { get; set; }

    public string Role { get; set; } = null!;

    public DateTime? Createdat { get; set; }

    public bool? Isactive { get; set; }

    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();

    public virtual ICollection<Master> Masters { get; set; } = new List<Master>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
