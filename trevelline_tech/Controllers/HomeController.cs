using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

using trevelline_tech.Models;
using trevelline_tech.ViewModels;

namespace trevelline_tech.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        public IActionResult Index()
        {
            var hero = _context.Heroes
                .Include(s=>s.Herosubtitles)
                .FirstOrDefault();

            var stats = _context.Herostats.ToList();

            var team = _context.Teams.ToList();

            var productTimeLine = _context.Productstimelines
                .OrderBy(x=>x.Year)
                .ToList();

            var clients = _context.Clients.ToList();

            var devDirection = _context.Devdirections
                .Include(x => x.DevelopmentDirectionsCategories)
                .ToList();

            var vacansies = _context.Vacancies
                .Include(l => l.Location)
                .ToList();

            var companyMedium = _context.Companymedia.ToList();

            var offices = _context.Offices.ToList();

            var benifits = _context.Benefits.ToList();

            var vm = new HomeViewModel
            {
                Hero = hero,
                HeroStats = stats,
                TeamMembers = team,
                ProductsTimeline = productTimeLine,
                Clients = clients,
                DevDirections = devDirection,
                Vacancies = vacansies,
                CompanyMedia = companyMedium,
                Offices = offices,
                Benefits = benifits,
                ContactRequest = new Contactsrequest()
            };

            return View(vm);
        }

        public async Task<IActionResult> UploadResume(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest();

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var folder = Path.Combine(_environment.WebRootPath, "resume");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok("/resume/" + fileName);
        }

        [HttpPost]
        public async Task<IActionResult> SendContact(HomeViewModel vm)
        {
            vm.ContactRequest.CreatedAt = DateTime.Now;
            _context.Contactsrequests.Add(vm.ContactRequest);
            await _context.SaveChangesAsync();

            return Ok();
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
