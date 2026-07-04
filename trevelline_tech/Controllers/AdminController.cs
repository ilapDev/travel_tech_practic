using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using trevelline_tech.Models;
using trevelline_tech.ViewModels;
using trevelline_tech.ViewModels.Admin;


namespace trevelline_tech.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        public IActionResult Index()
        {
            return View();
        }

        public AdminController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        private async Task<IActionResult> Save()
        {
            try
            {
                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Team
        public async Task<IActionResult> Team()
        {
            var model = await _context.Teams
                .OrderBy(x => x.FullName)
                .ToListAsync();

            return PartialView("Sections/_Team", model);
        }
        public IActionResult CreateTeam()
        {
            return PartialView("Modals/_TeamForm", new Team());
        }

        [HttpPost]
        public async Task<IActionResult> SaveTeam(Team team)
        {
            if (!ModelState.IsValid) 
                return BadRequest();

            if (team.Id == 0)
            {
                _context.Teams.Add(team);
            }
            else
            {
                var employee = await _context.Teams.FindAsync(team.Id);
                if (employee == null) 
                    return NotFound();

                employee.FullName = team.FullName;
                employee.Position = team.Position;
                employee.PhotoUrl = team.PhotoUrl;
                employee.TelegramUrl = team.TelegramUrl;
                employee.LinkedinUrl = team.LinkedinUrl;
            }
            await Save();

            return Ok();
        }

        public async Task<IActionResult> EditTeam(int id)
        {
            var employee = await _context.Teams.FindAsync(id);
            if (employee == null) 
                return NotFound();

            return PartialView("Modals/_TeamForm", employee);

        }

        public async Task<IActionResult> DeleteTeam(int id)
        {
            var employee = await _context.Teams.FindAsync(id);
            if (employee == null) 
                return NotFound();

            _context.Teams.Remove(employee);
            await Save();
            return Ok();

        }

        // Dashboard
        public IActionResult Dashboard()
        {
            var vm = new DashboardViewModel
            {
                TeamCount = _context.Teams.Count(),
                VacancyCount = _context.Vacancies.Count(),
                ClientCount = _context.Clients.Count(),
                ApplicationCount = _context.Contactsrequests.Count(),
                LastApplications = _context.Contactsrequests
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(5)
                    .ToList(),
                LastVacancies = _context.Vacancies
                    .Include(x => x.Location)
                    .OrderByDescending(x => x.Id)
                    .Take(5)
                    .ToList()
            };

            return PartialView("Sections/_Dashboard", vm);
        }

        // Gallery
        public IActionResult Gallery()
        {
            var media = _context.Companymedia.ToList();

            return PartialView("Sections/_Gallery", media);
        }
        public IActionResult CreateGallery()
        {
            return PartialView("Modals/_GalleryForm", new GalleryViewModel());
        }

        public IActionResult EditGallery(int id)
        {
            var vm = new GalleryViewModel
            {
                Gallery = _context.Companymedia.Find(id)!
            };

            return PartialView("Modals/_GalleryForm", vm);
        }

        public async Task<IActionResult> DeleteGallery(int id)
        {
            var media = await _context.Companymedia.FindAsync(id);

            if (media == null)
                return NotFound();

            _context.Companymedia.Remove(media);

            await _context.SaveChangesAsync();

            return Ok();
        }
       
        [HttpPost]
        public async Task<IActionResult> SaveGallery(GalleryViewModel vm)
        {
            var gallery = vm.Gallery;

            if (gallery.Id == 0)
            {
                _context.Companymedia.Add(gallery);
            }
            else
            {
                var db = await _context.Companymedia.FindAsync(gallery.Id);

                if (db == null)
                    return NotFound();
                db.Media = gallery.Media;
                db.Description = gallery.Description;
            }

            await Save();
            return Ok();
        }
        // Directions
        public IActionResult Directions()
        {
            var directions = _context.Devdirections
                .Include(x => x.DevelopmentDirectionsCategories)
                .ToList();

            return PartialView("Sections/_Directions", directions);
        }

        public IActionResult CreateDirection()
        {
            var vm = new DirectionViewModel
            {
                Categories = _context.Devdirectionscategories.ToList()
            };

            return PartialView("Modals/_DirectionForm", vm);
        }

        public IActionResult EditDirection(int id)
        {
            var direction = _context.Devdirections
                .Include(x => x.DevelopmentDirectionsCategories)
                .FirstOrDefault(x => x.Id == id);

            if (direction == null)
                return NotFound();

            var vm = new DirectionViewModel
            {
                Direction = direction,

                Categories = _context.Devdirectionscategories.ToList(),

                SelectedCategories = direction.DevelopmentDirectionsCategories
                    .Select(x => x.Id)
                    .ToList()
            };

            return PartialView("Modals/_DirectionForm", vm);
        }

        [HttpPost]
        public async Task<IActionResult> SaveDirection(DirectionViewModel vm)
        {
            Devdirection direction;

            if (vm.Direction.Id == 0)
            {
                direction = vm.Direction;
                _context.Devdirections.Add(direction);
            }
            else
            {
                direction = _context.Devdirections
                    .Include(x => x.DevelopmentDirectionsCategories)
                    .First(x => x.Id == vm.Direction.Id);
                direction.Title = vm.Direction.Title;
                direction.Description = vm.Direction.Description;
                direction.DevelopmentDirectionsCategories.Clear();
            }

            foreach (var id in vm.SelectedCategories)
            {
                var category = await _context.Devdirectionscategories.FindAsync(id);

                if (category != null)
                {
                    direction.DevelopmentDirectionsCategories.Add(category);
                }
            }

            await Save();
            return Ok();
        }

        public async Task<IActionResult> DeleteDirection(int id)
        {
            var direction = await _context.Devdirections
                .Include(x => x.DevelopmentDirectionsCategories)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (direction == null)
                return NotFound();

            direction.DevelopmentDirectionsCategories.Clear();
            await Save();
            _context.Devdirections.Remove(direction);
            await Save();
            return Ok();
        }

        // Clients
        public IActionResult Clients()
        {
            var clients = _context.Clients.ToList();
            return PartialView("Sections/_Clients", clients);
        }

        public IActionResult CreateClient()
        {
            return PartialView("Modals/_ClientForm", new ClientViewModel());
        }

        public IActionResult EditClient(int id)
        {
            var client = _context.Clients.FirstOrDefault(x => x.Id == id);

            if (client == null)
                return NotFound();

            var vm = new ClientViewModel
            {
                Client = client
            };

            return PartialView("Modals/_ClientForm", vm);
        }

        [HttpPost]
        public async Task<IActionResult> SaveClient(ClientViewModel vm)
        {
            string? logoPath = null;

            if (vm.Logo != null)
            {
                string folder = Path.Combine(_environment.WebRootPath, "images", "clients");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(vm.Logo.FileName);
                string fullPath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await vm.Logo.CopyToAsync(stream);
                }

                logoPath = "images/clients/" + fileName;
            }

            if (vm.Client.Id == 0)
            {
                if (logoPath != null)
                    vm.Client.LogoUrl = logoPath;

                _context.Clients.Add(vm.Client);
            }
            else
            {
                var client = await _context.Clients.FindAsync(vm.Client.Id);

                if (client == null)
                    return NotFound();

                client.Name = vm.Client.Name;

                if (logoPath != null)
                    client.LogoUrl = logoPath;
            }

            await Save();

            return Ok();
        }
        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return NotFound();

            _context.Clients.Remove(client);
            await Save();

            return Ok();
        }

        // Vacancies
        public IActionResult Vacancies()
        {
            var vacancies = _context.Vacancies
                .Include(x => x.Location)
                .ToList();

            return PartialView("Sections/_Vacancies", vacancies);
        }

        public IActionResult CreateVacancy()
        {
            var vm = new VacancyViewModel
            {
                Vacancy = new Vacancy(),
                Locations = _context.Locations.ToList()
            };

            return PartialView("Modals/_VacancyForm", vm);
        }

        public IActionResult EditVacancy(int id)
        {
            var vm = new VacancyViewModel
            {
                Vacancy = _context.Vacancies.Find(id)!,
                Locations = _context.Locations.ToList()
            };

            return PartialView("Modals/_VacancyForm", vm);
        }

        [HttpPost]
        public async Task<IActionResult> SaveVacancy(VacancyViewModel vm)
        {
            var vacancy = vm.Vacancy;
            if (vacancy.Id == 0)
            {
                _context.Vacancies.Add(vacancy);
            }
            else
            {
                var db = await _context.Vacancies.FindAsync(vacancy.Id);
                db.Title = vacancy.Title;
                db.LocationId = vacancy.LocationId;
                db.VacancyUrl = vacancy.VacancyUrl;
                db.IsActive = vacancy.IsActive;
            }
            await _context.SaveChangesAsync();

            return Ok();
        }
        public async Task<IActionResult> DeleteVacancy(int id)
        {
            var vacancy = await _context.Vacancies.FindAsync(id);

            if (vacancy == null)
                return NotFound();
            _context.Vacancies.Remove(vacancy);
            await Save();

            return Ok();
        }

        // Hero
        public IActionResult Hero()
        {
            var hero = _context.Heroes
                .Include(x => x.Herosubtitles)
                .Include(x => x.Herostats)
                .FirstOrDefault();

            return PartialView("Sections/_Hero", hero);
        }
       
        
        public IActionResult EditHero()
        {
            var hero = _context.Heroes.FirstOrDefault();
            return PartialView("Modals/_HeroForm", hero);
        }

        [HttpPost]
        public async Task<IActionResult> SaveHero(Hero hero)
        {
            if (hero.Id == 0)
            {
                _context.Heroes.Add(hero);
            }
            else
            {
                _context.Heroes.Update(hero);
            }
            await Save();

            return Ok();
        }

        // HeroStats
        public IActionResult HeroStats()
        {
            var stats = _context.Herostats.ToList();
            return PartialView("Sections/_HeroStats", stats);
        }

        public IActionResult CreateHeroStat()
        {
            return PartialView("Modals/_HeroStatForm", new Herostat());
        }

        public IActionResult EditHeroStat(int id)
        {
            var stat = _context.Herostats.Find(id);
            return PartialView("Modals/_HeroStatForm", stat);
        }


        [HttpPost]
        public async Task<IActionResult> SaveHeroStat(Herostat stat)
        {
            if (stat.Id == 0)
            {
                stat.HeroId = 1;
                _context.Herostats.Add(stat);
            }
            else
            {
                _context.Herostats.Update(stat);
            }
            await _context.SaveChangesAsync();

            return Ok();
        }

        public async Task<IActionResult> DeleteHeroStat(int id)
        {
            var stat = await _context.Herostats.FindAsync(id);

            if (stat == null)
                return NotFound();
            _context.Herostats.Remove(stat);

            await Save();

            return Ok();
        }


        // HeroSubtitle
        public IActionResult HeroSubtitle()
        {
            var subtitles = _context.Herosubtitles.ToList();

            return PartialView("Sections/_HeroSubtitle", subtitles);
        }

        public IActionResult CreateHeroSubtitle()

        {
            return PartialView("Modals/_HeroSubtitleForm", new Herosubtitle());
        }

        public IActionResult EditHeroSubtitle(int id)
        {
            var subtitle = _context.Herosubtitles.Find(id);
            return PartialView("Modals/_HeroSubtitleForm", subtitle);
        }


        [HttpPost]
        public async Task<IActionResult> SaveHeroSubtitle(Herosubtitle subtitle)
        {
            if (subtitle.Id == 0)
            {
                subtitle.HeroId = 1;
                _context.Herosubtitles.Add(subtitle);
            }
            else
            {
                var subtitleDb = await _context.Herosubtitles.FindAsync(subtitle.Id);

                if (subtitleDb == null)
                    return NotFound();
                subtitleDb.Text = subtitle.Text;
                await Save();

                return Ok();
            }
            await _context.SaveChangesAsync();

            return Ok();
        }

        public async Task<IActionResult> DeleteHeroSubtitle(int id)
        {
            var subtitle = await _context.Herosubtitles.FindAsync(id);
            if (subtitle == null)
                return NotFound();

            _context.Herosubtitles.Remove(subtitle);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // Offices
        public IActionResult Offices()
        {
            var list = _context.Offices.ToList();
            return PartialView("Sections/_Offices", list);
        }

        public IActionResult EditOffice(int? id)
        {
            if (id == null)
                return PartialView("Modals/_EditOffice", new Office());

            var item = _context.Offices.Find(id);

            if (item == null)
                return NotFound();

            return PartialView("Modals/_EditOffice", item);
        }

        [HttpPost]
        public async Task<IActionResult> SaveOffice(Office office)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (office.Id == 0)
            {
                _context.Offices.Add(office);
            }
            else
            {
                var db = await _context.Offices.FindAsync(office.Id);

                if (db == null)
                    return NotFound();

                db.City = office.City;
                db.Description = office.Description;
                db.PhotoUrl = office.PhotoUrl;
            }

            await Save();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteOffice(int id)
        {
            var item = await _context.Offices.FindAsync(id);

            if (item == null)
                return NotFound();

            _context.Offices.Remove(item);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // Benefits
        public IActionResult Benefits()
        {
            var list = _context.Benefits.ToList();
            return PartialView("Sections/_Benefits", list);
        }
        public IActionResult EditBenefit(int? id)
        {
            if (id == null)
                return PartialView("Modals/_EditBenefit", new Benefit());

            var item = _context.Benefits.Find(id);

            if (item == null)
                return NotFound();

            return PartialView("Modals/_EditBenefit", item);
        }

        [HttpPost]
        public async Task<IActionResult> SaveBenefit(Benefit benefit)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (benefit.Id == 0)
            {
                _context.Benefits.Add(benefit);
            }
            else
            {
                var db = await _context.Benefits.FindAsync(benefit.Id);

                if (db == null)
                    return NotFound();

                db.Title = benefit.Title;
                db.Description = benefit.Description;
                db.IconUrl = benefit.IconUrl;
            }
            await Save();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBenefit(int id)
        {
            var item = await _context.Benefits.FindAsync(id);

            if (item == null)
                return NotFound();
            _context.Benefits.Remove(item);
            await Save();

            return Ok();
        }

        // Applications
        public IActionResult Applications()
        {
            var list = _context.Contactsrequests
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return PartialView("Sections/_Applications", list);
        }

        public IActionResult ApplicationDetails(int id)
        {
            var application = _context.Contactsrequests
                .FirstOrDefault(x => x.Id == id);

            if (application == null)
                return NotFound();

            return PartialView("Modals/_ApplicationDetails", application);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            var item = await _context.Contactsrequests.FindAsync(id);

            if (item == null)
                return NotFound();

            _context.Contactsrequests.Remove(item);
            await Save();

            return Ok();
        }

        // Timeline
        public IActionResult Timeline()
        {
            var timeline = _context.Productstimelines
                                   .OrderBy(t => t.Year)
                                   .ToList();

            return PartialView("Sections/_Timeline", timeline);
        }
        public IActionResult EditTimeline(int? id)
        {
            try
            {
                if (id == null)
                    return PartialView("Modals/_EditTimeline", new Productstimeline());

                var item = _context.Productstimelines.Find(id);

                if (item == null)
                    return NotFound();

                return PartialView("Modals/_EditTimeline", item);
            }
            catch (Exception ex)
            {
                return Content(ex.ToString());
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveTimeline(Productstimeline timeline)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (timeline.Id == 0)
            {
                _context.Productstimelines.Add(timeline);
            }
            else
            {
                var db = await _context.Productstimelines.FindAsync(timeline.Id);

                if (db == null)
                    return NotFound();

                db.Year = timeline.Year;
                db.Name = timeline.Name;
                db.Type = timeline.Type;
                db.Description = timeline.Description;
            }
            await Save();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTimeline(int id)
        {
            var item = await _context.Productstimelines.FindAsync(id);
            if (item == null)
                return NotFound();

            _context.Productstimelines.Remove(item);
            await Save();

            return Ok();
        }

        // UploadImage
        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile image, string folder)
        {
            if (image == null || image.Length == 0)
                return BadRequest();

            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);

            var directory = Path.Combine(
                _environment.WebRootPath,
                "images",
                folder);

            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var path = Path.Combine(directory, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return Ok($"/images/{folder}/{fileName}");
        }
    }
}
