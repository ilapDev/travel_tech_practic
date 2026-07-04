using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Productstimeline
{
    public int Id { get; set; }

    public short Year { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Description { get; set; } = null!;
}
