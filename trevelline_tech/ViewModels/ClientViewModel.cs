using Microsoft.AspNetCore.Http;
using trevelline_tech.Models;

namespace trevelline_tech.ViewModels.Admin
{
    public class ClientViewModel
    {
        public Client Client { get; set; } = new();
        public IFormFile? Logo { get; set; }
    }
}