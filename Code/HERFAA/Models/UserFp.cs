using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class UserFp
{
    public decimal Id { get; set; }

    public string? Fname { get; set; }

    public string? Lname { get; set; }

    public string? Gender { get; set; }

    public DateTime? Dateofbirth { get; set; }

    public string? Phonenumber { get; set; }

    public string? Imagepath { get; set; }

    public string? Proofofprofessiondocumentpath { get; set; }

    public string? Description { get; set; }

    public decimal? Salary { get; set; }

    public string? Owner { get; set; }

    public string? Checkadmin { get; set; }

    public virtual ICollection<FeedbackFp> FeedbackFps { get; } = new List<FeedbackFp>();

    public virtual ICollection<LoginFp> LoginFps { get; } = new List<LoginFp>();

    public virtual ICollection<MyloginFp> MyloginFps { get; } = new List<MyloginFp>();

    public virtual ICollection<OrderFp> OrderFps { get; } = new List<OrderFp>();

    public virtual ICollection<ProductFp> ProductFps { get; } = new List<ProductFp>();

    public virtual ICollection<VisacardFp> VisacardFps { get; } = new List<VisacardFp>();
}
