using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class BookTask
{
    public decimal Id { get; set; }

    public string? Bookname { get; set; }

    public string? Tunername { get; set; }

    public string? Publisher { get; set; }

    public DateTime? Dateofpublication { get; set; }

    public string? Description { get; set; }

    public string? Emailfortuner { get; set; }

    public string? Phonenumberfortuner { get; set; }

    public string? Emailforpublisher { get; set; }

    public string? Phonenumberforpublisher { get; set; }

    public string? Bookpath { get; set; }
}
