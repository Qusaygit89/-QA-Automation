using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class OrderFp
{
    public decimal Id { get; set; }

    public DateTime? Dateorder { get; set; }

    public decimal? Productid { get; set; }

    public decimal? Quantity { get; set; }

    public string? Usercheck { get; set; }

    public decimal? Userid { get; set; }

    public virtual ProductFp? Product { get; set; }

    public virtual UserFp? User { get; set; }
}
