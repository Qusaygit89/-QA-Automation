using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class BankvisaFp
{
    public decimal Id { get; set; }

    public string Cardnumber { get; set; } = null!;

    public string? Cardholdername { get; set; }

    public string? Cvv { get; set; }

    public DateTime Expirationdate { get; set; }

    public decimal? Availablebalance { get; set; }
}
