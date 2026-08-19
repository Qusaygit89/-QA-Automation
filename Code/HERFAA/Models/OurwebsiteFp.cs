using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class OurwebsiteFp
{
    public decimal Id { get; set; }

    public string? Namewebsite { get; set; }

    public string? Phonenumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? Mappath { get; set; }

    public string? Descriptionfooter { get; set; }

    public string? Fax { get; set; }

    public string? LinkFacebook { get; set; }

    public string? LinkInstagram { get; set; }

    public string? LinkLinkedin { get; set; }

    public string? LinkTwitter { get; set; }

    public string? YearCopyright { get; set; }

    public string? Logopath { get; set; }

    public string? Contactusimgpath { get; set; }

    public decimal? Costhostanddomainperyear { get; set; }

    public decimal? Commissionrate { get; set; }

    public virtual ICollection<AboutusFp> AboutusFps { get; } = new List<AboutusFp>();

    public virtual ICollection<ContactusFp> ContactusFps { get; } = new List<ContactusFp>();

    public virtual ICollection<SliderFp> SliderFps { get; } = new List<SliderFp>();
}
