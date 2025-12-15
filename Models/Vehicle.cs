using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AutoRepair.Models;

/// <summary>
/// Автомобили клиентов
/// </summary>
public partial class Vehicle
{
    public int Id { get; set; }

    // ===== FK =====
    [Required(ErrorMessage = "Клиент обязателен")]
    [Display(Name = "Клиент")]
    public int Clientid { get; set; }

    // ===== FIELDS =====
    [Required(ErrorMessage = "Марка автомобиля обязательна")]
    [StringLength(100, ErrorMessage = "Марка не может превышать 100 символов")]
    [Display(Name = "Марка")]
    public string Brand { get; set; } = null!;

    [Required(ErrorMessage = "Модель автомобиля обязательна")]
    [StringLength(100, ErrorMessage = "Модель не может превышать 100 символов")]
    [Display(Name = "Модель")]
    public string Model { get; set; } = null!;

    [Range(1900, 2100, ErrorMessage = "Год выпуска должен быть между 1900 и 2100")]
    [Display(Name = "Год выпуска")]
    public int? Year { get; set; }

    [Required(ErrorMessage = "Государственный номер обязателен")]
    [StringLength(20, ErrorMessage = "Государственный номер не может превышать 20 символов")]
    [Display(Name = "Государственный номер")]
    public string Licenseplate { get; set; } = null!;

    [StringLength(50, ErrorMessage = "VIN не может превышать 50 символов")]
    [Display(Name = "VIN номер")]
    public string? Vin { get; set; }

    [Range(0, 10000000, ErrorMessage = "Пробег должен быть положительным числом")]
    [Display(Name = "Пробег (км)")]
    public int? Mileage { get; set; }

    [StringLength(50, ErrorMessage = "Цвет не может превышать 50 символов")]
    [Display(Name = "Цвет")]
    public string? Color { get; set; }

    public DateTime? Createdat { get; set; }

    // ===== NAVIGATION =====

    public virtual ICollection<Acceptancetransferact> Acceptancetransferacts { get; set; }
        = new List<Acceptancetransferact>();

    // 🔴 КЛЮЧЕВОЕ ИСПРАВЛЕНИЕ
    // Navigation НЕ обязательная, EF загрузит её сам при необходимости
    [BindNever]
    public virtual Client? Client { get; set; }

    public virtual ICollection<Request> Requests { get; set; }
        = new List<Request>();

    public virtual ICollection<Servicehistory> Servicehistories { get; set; }
        = new List<Servicehistory>();
}
