using Microsoft.EntityFrameworkCore;
using trevelline_tech.Models;
using Xunit;

namespace trevelline_tech.Tests.Tests;

public class HeroTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Update_Hero_Title()
    {
        using var context = CreateContext();

        context.Heroes.Add(new Hero
        {
            Id = 1,
            Title = "Old"
        });

        await context.SaveChangesAsync();

        var hero = await context.Heroes.FindAsync(1);

        hero.Title = "New";

        await context.SaveChangesAsync();

        Assert.Equal(
            "New",
            context.Heroes.First().Title);
    }
}