using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class ContactusFp
{
    public decimal Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Phonenumber { get; set; }

    public string? Subject { get; set; }

    public string? Message { get; set; }

    public decimal? WebsiteId { get; set; }

    public string? Respond { get; set; }

    public virtual OurwebsiteFp? Website { get; set; }
}
