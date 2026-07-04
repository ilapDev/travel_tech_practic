using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Client
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string LogoUrl { get; set; } = null!;
}
