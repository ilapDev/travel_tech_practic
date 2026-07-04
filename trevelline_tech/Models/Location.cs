using System;
using System.Collections.Generic;

namespace trevelline_tech.Models;

public partial class Location
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
}
