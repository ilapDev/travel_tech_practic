using Microsoft.EntityFrameworkCore;
using trevelline_tech.Models;
using Xunit;

namespace trevelline_tech.Tests;

public class ContactRequestTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Create_Request_Should_Save()
    {
        using var context = CreateContext();

        context.Contactsrequests.Add(new Contactsrequest
        {
            Name = "Илья",
            Phone = "899999999",
            Email = "mail@mail.ru",
            Direction = "Backend",
            Message = "Test",
            ResumeUrl = "/resume.pdf",
            CreatedAt = DateTime.Now
        });

        await context.SaveChangesAsync();

        Assert.Single(context.Contactsrequests);

        Assert.Equal(
            "Илья",
            context.Contactsrequests.First().Name);
    }
}