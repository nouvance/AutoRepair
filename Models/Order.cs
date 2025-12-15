using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoRepair.Models;

/// <summary>
/// Заказы на выполнение работ
/// </summary>
public partial class Order
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Заявка обязательна")]
    [Display(Name = "Заявка")]
    public int Requestid { get; set; }

    [Display(Name = "Мастер")]
    public int? Masterid { get; set; }

    [Required(ErrorMessage = "Статус обязателен")]
    [Display(Name = "Статус")]
    public string Status { get; set; } = null!;

    [Range(0, 9999999.99, ErrorMessage = "Общая стоимость должна быть положительной")]
    [Display(Name = "Общая стоимость")]
    [DataType(DataType.Currency)]
    public decimal? Totalprice { get; set; }

    [Display(Name = "Дата начала")]
    [DataType(DataType.DateTime)]
    public DateTime? Startdate { get; set; }

    [Display(Name = "Дата окончания")]
    [DataType(DataType.DateTime)]
    public DateTime? Enddate { get; set; }

    [Display(Name = "Запланированная дата")]
    [DataType(DataType.DateTime)]
    public DateTime? Scheduleddate { get; set; }

    public DateTime? Createdat { get; set; }

    public DateTime? Updatedat { get; set; }

    [StringLength(1000, ErrorMessage = "Примечания не могут превышать 1000 символов")]
    [Display(Name = "Примечания")]
    public string? Notes { get; set; }

    public virtual ICollection<Acceptancetransferact> Acceptancetransferacts { get; set; } = new List<Acceptancetransferact>();

    public virtual Master? Master { get; set; }

    public virtual ICollection<Masterschedule> Masterschedules { get; set; } = new List<Masterschedule>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<Orderpart> Orderparts { get; set; } = new List<Orderpart>();

    public virtual ICollection<Orderservice> Orderservices { get; set; } = new List<Orderservice>();

    [BindNever]
    public virtual Request? Request { get; set; }

    public virtual ICollection<Servicehistory> Servicehistories { get; set; } = new List<Servicehistory>();

    public virtual ICollection<Technicalinspection> Technicalinspections { get; set; } = new List<Technicalinspection>();
}
