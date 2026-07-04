using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Team
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string PhotoUrl { get; set; } = null!;

    public string Position { get; set; } = null!;

    public string? TelegramUrl { get; set; }

    public string? LinkedinUrl { get; set; }
}
