using trevelline_tech.Models;

namespace trevelline_tech.ViewModels.Admin;

public class DashboardViewModel
{
    public int TeamCount { get; set; }
    public int VacancyCount { get; set; }
    public int ClientCount { get; set; }
    public int ApplicationCount { get; set; }
    public List<Contactsrequest> LastApplications { get; set; } = new();
    public List<Vacancy> LastVacancies { get; set; } = new();
}