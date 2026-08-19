using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class SliderFp
{
    public decimal Id { get; set; }

    public string? Imagepath { get; set; }

    public string? Welcomesentence { get; set; }

    public decimal? WebsiteId { get; set; }

    public virtual OurwebsiteFp? Website { get; set; }
}
