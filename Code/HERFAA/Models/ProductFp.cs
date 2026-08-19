using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class ProductFp
{
    public decimal Id { get; set; }

    public string? Name { get; set; }

    public decimal? Price { get; set; }

    public decimal? Sale { get; set; }

    public string? Description { get; set; }

    public string? Imagepath { get; set; }

    public decimal? Categoryid { get; set; }

    public decimal? UseridVendor { get; set; }

    public decimal? Numberliked { get; set; }

    public virtual CategoryFp? Category { get; set; }

    public virtual ICollection<OrderFp> OrderFps { get; } = new List<OrderFp>();

    public virtual UserFp? UseridVendorNavigation { get; set; }
}
