using trevelline_tech.Models;

namespace trevelline_tech.ViewModels
{
    public class DirectionViewModel
    {
        public Devdirection Direction { get; set; } = new();
        public List<Devdirectionscategory> Categories { get; set; } = new();
        public List<int> SelectedCategories { get; set; } = new();
    }
}

