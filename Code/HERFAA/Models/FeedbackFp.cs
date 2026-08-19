using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class FeedbackFp
{
    public decimal Id { get; set; }

    public string? Feedback { get; set; }

    public decimal? Evaluation { get; set; }

    public string? Checkadmin { get; set; }

    public decimal? Userid { get; set; }

    public virtual UserFp? User { get; set; }
}
