using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Office
{
    public int Id { get; set; }

    public string City { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string PhotoUrl { get; set; } = null!;
}
