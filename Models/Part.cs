using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoRepair.Models;

/// <summary>
/// Запчасти на складе
/// </summary>
public partial class Part
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название запчасти обязательно")]
    [StringLength(255, ErrorMessage = "Название не может превышать 255 символов")]
    [Display(Name = "Название")]
    public string Name { get; set; } = null!;

    [StringLength(100, ErrorMessage = "Артикул не может превышать 100 символов")]
    [Display(Name = "Артикул")]
    public string? Partnumber { get; set; }

    [StringLength(100, ErrorMessage = "Производитель не может превышать 100 символов")]
    [Display(Name = "Производитель")]
    public string? Manufacturer { get; set; }

    [Required(ErrorMessage = "Цена обязательна")]
    [Range(0.01, 9999999.99, ErrorMessage = "Цена должна быть больше 0")]
    [Display(Name = "Цена")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Количество на складе не может быть отрицательным")]
    [Display(Name = "Количество на складе")]
    public int? Quantityinstock { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Минимальное количество не может быть отрицательным")]
    [Display(Name = "Минимальное количество")]
    public int? Minimumquantity { get; set; }

    [StringLength(50, ErrorMessage = "Единица измерения не может превышать 50 символов")]
    [Display(Name = "Единица измерения")]
    public string? Unit { get; set; }

    public bool? Isactive { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Orderpart> Orderparts { get; set; } = new List<Orderpart>();

    public virtual ICollection<Partorder> Partorders { get; set; } = new List<Partorder>();
}
