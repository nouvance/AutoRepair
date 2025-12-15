using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoRepair.Models;

/// <summary>
/// Типы услуг/работ
/// </summary>
public partial class Servicetype
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название услуги обязательно")]
    [StringLength(255, ErrorMessage = "Название не может превышать 255 символов")]
    [Display(Name = "Название услуги")]
    public string Name { get; set; } = null!;

    [StringLength(1000, ErrorMessage = "Описание не может превышать 1000 символов")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Range(0, 9999999.99, ErrorMessage = "Базовая цена должна быть положительной")]
    [Display(Name = "Базовая цена")]
    [DataType(DataType.Currency)]
    public decimal? Baseprice { get; set; }

    [Range(1, 1440, ErrorMessage = "Длительность должна быть от 1 до 1440 минут (24 часа)")]
    [Display(Name = "Примерная длительность (минуты)")]
    public int? Estimatedduration { get; set; }

    public bool? Isactive { get; set; }

    public virtual ICollection<Additionalwork> Additionalworks { get; set; } = new List<Additionalwork>();

    public virtual ICollection<Orderservice> Orderservices { get; set; } = new List<Orderservice>();

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();

    public virtual ICollection<Servicehistory> Servicehistories { get; set; } = new List<Servicehistory>();
}
