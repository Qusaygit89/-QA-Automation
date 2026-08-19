using System;
using System.Collections.Generic;

namespace HERFAA.Models;

public partial class MyloginFp
{
    public decimal Id { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public decimal? Userid { get; set; }

    public decimal? Roleid { get; set; }

    public virtual RolesFp? Role { get; set; }

    public virtual UserFp? User { get; set; }
}
