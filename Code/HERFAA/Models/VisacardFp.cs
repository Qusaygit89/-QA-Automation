using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class VisacardFp
{
    public decimal Id { get; set; }

    public string? Cardnumber { get; set; }

    public string? Cardholdername { get; set; }

    public string? Cvv { get; set; }

    public DateTime? Expirationdate { get; set; }

    public decimal? Userid { get; set; }

    public virtual UserFp? User { get; set; }
}
