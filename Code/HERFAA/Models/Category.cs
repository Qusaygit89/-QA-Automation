using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class Category
{
    public decimal Id { get; set; }

    public string? CategoryName { get; set; }

    public string? ImagePath { get; set; }

    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
