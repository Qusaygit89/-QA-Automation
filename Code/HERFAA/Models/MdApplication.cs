using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class MdApplication
{
    public decimal Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? BaseDir { get; set; }

    public string? OutputDir { get; set; }

    public string? BackupDir { get; set; }

    public decimal? Inplace { get; set; }

    public decimal ProjectIdFk { get; set; }

    public decimal SecurityGroupId { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? LastUpdatedOn { get; set; }

    public string? LastUpdatedBy { get; set; }
}
