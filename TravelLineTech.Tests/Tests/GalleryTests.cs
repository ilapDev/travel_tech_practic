using Microsoft.EntityFrameworkCore;
using trevelline_tech.Models;
using Xunit;

namespace trevelline_tech.Tests.Tests;

public class GalleryTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Add_Gallery_Image()
    {
        using var context = CreateContext();

        context.Companymedia.Add(new Companymedium
        {
            Media = "/gallery/test.jpg",
            Description = "Photo"
        });

        await context.SaveChangesAsync();

        Assert.Single(context.Companymedia);

        Assert.Equal(
            "/gallery/test.jpg",
            context.Companymedia.First().Media);
    }
}