using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AutoRepair.Models;

/// <summary>
/// Мастера автосервиса
/// </summary>
public partial class Master
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Пользователь обязателен")]
    [Display(Name = "Пользователь")]
    public int Userid { get; set; }

    [StringLength(255, ErrorMessage = "Специализация не может превышать 255 символов")]
    [Display(Name = "Специализация")]
    public string? Specialization { get; set; }

    [Range(0, 50, ErrorMessage = "Опыт работы должен быть от 0 до 50 лет")]
    [Display(Name = "Опыт работы (лет)")]
    public int? Experienceyears { get; set; }

    public bool? Isavailable { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Masterschedule> Masterschedules { get; set; } = new List<Masterschedule>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Servicehistory> Servicehistories { get; set; } = new List<Servicehistory>();

    public virtual ICollection<Technicalinspection> Technicalinspections { get; set; } = new List<Technicalinspection>();

    [BindNever]
    public virtual User? User { get; set; }
}
