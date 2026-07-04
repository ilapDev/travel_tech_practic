using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Devdirection
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<Devdirectionscategory> DevelopmentDirectionsCategories { get; set; } = new List<Devdirectionscategory>();
}
