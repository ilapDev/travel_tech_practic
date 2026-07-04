using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int UsersRoleId { get; set; }

    public virtual Usersrole UsersRole { get; set; } = null!;
}
