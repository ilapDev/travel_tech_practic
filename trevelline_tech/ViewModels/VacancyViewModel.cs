using trevelline_tech.Models;

namespace trevelline_tech.ViewModels;

public class VacancyViewModel
{
    public Vacancy Vacancy { get; set; } = new();
    public List<Location> Locations { get; set; } = new();
}