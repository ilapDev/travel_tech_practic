using Microsoft.EntityFrameworkCore;
using trevelline_tech.Models;
using Xunit;

namespace trevelline_tech.Tests.Tests;

public class DirectionTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Create_Direction()
    {
        using var context = CreateContext();

        context.Devdirections.Add(new Devdirection
        {
            Title = "Backend",
            Description = ".NET"
        });

        await context.SaveChangesAsync();

        Assert.Single(context.Devdirections);

        Assert.Equal(
            "Backend",
            context.Devdirections.First().Title);
    }
}