using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class AboutusFp
{
    public decimal Id { get; set; }

    public string? ImagepathHomepage { get; set; }

    public string? WelcomesentenceHomepage { get; set; }

    public string? DescriptionHomepage { get; set; }

    public string? ImagepathAboutuspage { get; set; }

    public string? WelcomesentenceAboutuspage { get; set; }

    public string? DescriptionAboutuspage { get; set; }

    public string? VideopathAboutuspage { get; set; }

    public string? OurvisionDescriptionAboutuspage { get; set; }

    public string? ImagepathOurvisionAboutuspage { get; set; }

    public decimal? WebsiteId { get; set; }

    public string? ImagepathVideoAbout { get; set; }

    public string? WelcomesentenceVideoAbout { get; set; }

    public virtual OurwebsiteFp? Website { get; set; }
}
