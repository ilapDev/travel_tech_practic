using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Companymedium
{
    public int Id { get; set; }

    public string Media { get; set; } = null!;

    public string Description { get; set; } = null!;
}
