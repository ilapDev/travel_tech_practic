using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Herostat
{
    public int Id { get; set; }

    public string Value { get; set; } = null!;

    public string Label { get; set; } = null!;

    public int HeroId { get; set; }

    public virtual Hero Hero { get; set; } = null!;
}
