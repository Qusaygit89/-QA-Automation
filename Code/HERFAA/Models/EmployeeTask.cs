using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class EmployeeTask
{
    public decimal Id { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }

    public string? Ssn { get; set; }

    public string? Nationality { get; set; }

    public DateTime? Dateofbirth { get; set; }

    public string? Gender { get; set; }

    public string? Address { get; set; }

    public string? Email { get; set; }

    public string? Phonenumber { get; set; }

    public string? Description { get; set; }

    public DateTime? Dateofbeinghired { get; set; }

    public decimal? Salary { get; set; }

    public string? Imagepath { get; set; }
}
