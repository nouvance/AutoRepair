using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AutoRepair.Models;

/// <summary>
/// Информация о клиентах
/// </summary>
public partial class Client
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Пользователь обязателен")]
    [Display(Name = "Пользователь")]
    public int Userid { get; set; }

    [StringLength(500, ErrorMessage = "Адрес не может превышать 500 символов")]
    [Display(Name = "Адрес")]
    public string? Address { get; set; }

    [StringLength(1000, ErrorMessage = "Примечания не могут превышать 1000 символов")]
    [Display(Name = "Примечания")]
    public string? Notes { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Acceptancetransferact> Acceptancetransferacts { get; set; } = new List<Acceptancetransferact>();

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();

    [BindNever]
    public virtual User? User { get; set; }

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
