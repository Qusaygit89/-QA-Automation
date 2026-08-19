using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class Customer
{
    public decimal Id { get; set; }

    public string? Fname { get; set; }

    public string? Lname { get; set; }

    public string? ImagePath { get; set; }

    public virtual ICollection<ProductCustomer> ProductCustomers { get; } = new List<ProductCustomer>();

    public virtual ICollection<UserLogin> UserLogins { get; } = new List<UserLogin>();
}
