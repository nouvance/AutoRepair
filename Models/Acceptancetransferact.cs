using System;
using System.Collections.Generic;

namespace AutoRepair.Models;

/// <summary>
/// Акты приема-передачи автомобилей (из диаграммы)
/// </summary>
public partial class Acceptancetransferact
{
    public int Id { get; set; }

    public int Orderid { get; set; }

    public int Clientid { get; set; }

    public int Vehicleid { get; set; }

    public DateTime Actdate { get; set; }

    public string? Clientsignature { get; set; }

    public string? Administratorsignature { get; set; }

    public string? Finalreport { get; set; }

    public decimal Totalamount { get; set; }

    public string? Paymentstatus { get; set; }

    public DateTime? Paymentdate { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
