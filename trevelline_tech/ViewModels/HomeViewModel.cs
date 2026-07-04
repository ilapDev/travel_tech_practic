using trevelline_tech.Models;

namespace trevelline_tech.ViewModels
{
    public class HomeViewModel
    {
        public Hero Hero { get; set; }
        public List<Herostat> HeroStats { get; set; } = [];
        public List<Team> TeamMembers { get; set; } = [];
        public List<Productstimeline> ProductsTimeline { get; set; } = [];
        public List<Client> Clients { get; set; } = [];
        public List<Devdirection> DevDirections { get; set; } = [];
        public List<Vacancy> Vacancies { get; set; } = [];
        public List<Companymedium> CompanyMedia { get; set; } = [];
        public List<Office> Offices { get; set; } = [];
        public List<Benefit> Benefits { get; set; } = [];
        public Contactsrequest ContactRequest { get; set; } = new();
        
    }
}
