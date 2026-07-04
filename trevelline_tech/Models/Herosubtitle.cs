using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Herosubtitle
{
    public int Id { get; set; }

    public string Text { get; set; } = null!;

    public int HeroId { get; set; }

    public virtual Hero Hero { get; set; } = null!;
}
