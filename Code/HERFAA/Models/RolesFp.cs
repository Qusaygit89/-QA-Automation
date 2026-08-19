using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class RolesFp
{
    public decimal Id { get; set; }

    public string? Rolename { get; set; }

    public virtual ICollection<LoginFp> LoginFps { get; } = new List<LoginFp>();

    public virtual ICollection<MyloginFp> MyloginFps { get; } = new List<MyloginFp>();
}
