using Microsoft.EntityFrameworkCore;
using trevelline_tech.Models;
using Xunit;

namespace TravelLineTech.Tests.Tests;

public class VacancyTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AddVacancy_Should_Save_To_Database()
    {
        using var context = CreateContext();

        context.Locations.Add(new Location
        {
            Id = 1,
            Title = "Москва"
        });

        await context.SaveChangesAsync();

        var vacancy = new Vacancy
        {
            Title = "Backend Developer",
            VacancyUrl = "https://hh.ru",
            LocationId = 1,
            IsActive = true
        };

        context.Vacancies.Add(vacancy);

        await context.SaveChangesAsync();

        Assert.Equal(1, context.Vacancies.Count());

        Assert.Equal("Backend Developer",
            context.Vacancies.First().Title);
    }
}