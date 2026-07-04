using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Usersrole
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
