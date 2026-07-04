using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Vacancy
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int LocationId { get; set; }

    public string VacancyUrl { get; set; } = null!;

    public bool? IsActive { get; set; }

    public virtual Location Location { get; set; } = null!;
}
