using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Devdirectionscategory
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<Devdirection> DevelopmentDirections { get; set; } = new List<Devdirection>();
}
