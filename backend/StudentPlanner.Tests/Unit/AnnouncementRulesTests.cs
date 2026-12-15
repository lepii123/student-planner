using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>
/// Prijelazi statusa obavijesti (D49): objaviti skicu ili povučenu, povući samo objavljenu. Mijenjati
/// smiju autor i Admin (D64).
/// </summary>
public sealed class AnnouncementRulesTests
{
    [Theory]
    [InlineData(AnnouncementStatus.Draft, true)]
    [InlineData(AnnouncementStatus.Withdrawn, true)]
    [InlineData(AnnouncementStatus.Published, false)]
    public void CanPublish_DraftOrWithdrawn(AnnouncementStatus status, bool expected)
    {
        Assert.Equal(expected, AnnouncementRules.CanPublish(status));
    }

    [Theory]
    [InlineData(AnnouncementStatus.Published, true)]
    [InlineData(AnnouncementStatus.Draft, false)]
    [InlineData(AnnouncementStatus.Withdrawn, false)]
    public void CanWithdraw_OnlyPublished(AnnouncementStatus status, bool expected)
    {
        Assert.Equal(expected, AnnouncementRules.CanWithdraw(status));
    }

    [Theory]
    [InlineData("autor", false, true)]   // Urednik, svoja obavijest
    [InlineData("drugi", false, false)]  // Urednik, tuđa obavijest
    [InlineData("drugi", true, true)]    // Admin, tuđa obavijest
    [InlineData("autor", true, true)]    // Admin, svoja obavijest
    public void CanModify_AuthorOrAdmin(string userId, bool isAdmin, bool expected)
    {
        Assert.Equal(expected, AnnouncementRules.CanModify("autor", new CmsUser(userId, isAdmin)));
    }
}
