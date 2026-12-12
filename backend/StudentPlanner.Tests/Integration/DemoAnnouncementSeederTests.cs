using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Demo obavijesti demo Urednika (D50): stvaraju se jednom; studenti vide samo objavljene.</summary>
[Collection(IntegrationCollection.Name)]
public sealed class DemoAnnouncementSeederTests(TestWebApplicationFactory factory)
{
    private const string DemoPassword = "demo1234";

    [Fact]
    public async Task Seed_CreatesPublishedAndDraft_Once()
    {
        await DemoUserSeeder.SeedAsync(factory.Services, DemoPassword);

        var first = await DemoAnnouncementSeeder.SeedAsync(factory.Services);
        var second = await DemoAnnouncementSeeder.SeedAsync(factory.Services); // Urednik već ima obavijesti

        Assert.True(first);
        Assert.False(second);
        // Izravno iz baze: obavijesti su zajedničke svim testovima, pa bi stranica popisa mogla
        // sadržavati i tuđe (i ne sve demo) obavijesti.
        List<Announcement> seeded;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            seeded = await db.Announcements.Where(a => a.Author!.Email == DemoAnnouncementSeeder.EditorEmail).ToListAsync();
        }
        Assert.Equal(DemoAnnouncementSeeder.Announcements.Length, seeded.Count);
        Assert.Equal(
            DemoAnnouncementSeeder.Announcements.Count(a => a.DaysAgo is null),
            seeded.Count(a => a.Status == AnnouncementStatus.Draft));

        var student = await TestUsers.LoggedInClientAsync(factory);
        var newest = DemoAnnouncementSeeder.Announcements.Where(a => a.DaysAgo is not null).MinBy(a => a.DaysAgo)!;
        var visible = await AnnouncementApi.ListAsync(student, "?category=" + newest.CategorySlug);
        Assert.Contains(visible.Items, a => a.Title == newest.Title);
    }
}
