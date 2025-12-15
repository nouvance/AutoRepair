using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoRepair.Models;

/// <summary>
/// Заявки от клиентов на ремонт
/// </summary>
public partial class Request
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Клиент обязателен")]
    [Display(Name = "Клиент")]
    public int Clientid { get; set; }

    [Required(ErrorMessage = "Автомобиль обязателен")]
    [Display(Name = "Автомобиль")]
    public int Vehicleid { get; set; }

    [Display(Name = "Тип услуги")]
    public int? Servicetypeid { get; set; }

    [Required(ErrorMessage = "Описание проблемы обязательно")]
    [StringLength(2000, ErrorMessage = "Описание не может превышать 2000 символов")]
    [Display(Name = "Описание проблемы")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Статус обязателен")]
    [Display(Name = "Статус")]
    public string Status { get; set; } = null!;

    [Display(Name = "Желаемая дата")]
    [DataType(DataType.DateTime)]
    public DateTime? Requesteddate { get; set; }

    public DateTime? Createdat { get; set; }

    public DateTime? Updatedat { get; set; }

    [BindNever]
    public virtual Client? Client { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Servicetype? Servicetype { get; set; }

    public virtual ICollection<Technicalinspection> Technicalinspections { get; set; } = new List<Technicalinspection>();

    [BindNever]
    public virtual Vehicle? Vehicle { get; set; }
}
