using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class CategoryFp
{
    public decimal Id { get; set; }

    public string? Name { get; set; }

    public string? Imagepath { get; set; }

    public virtual ICollection<ProductFp> ProductFps { get; } = new List<ProductFp>();
}
