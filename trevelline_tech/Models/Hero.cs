using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Hero
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<Herostat> Herostats { get; set; } = new List<Herostat>();

    public virtual ICollection<Herosubtitle> Herosubtitles { get; set; } = new List<Herosubtitle>();
}
