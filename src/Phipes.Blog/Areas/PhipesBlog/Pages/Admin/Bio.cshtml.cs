using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Phipes.Blog.Domain;
using Phipes.Blog.Routing;
using Phipes.Blog.Services;

namespace Phipes.Blog.Areas.PhipesBlog.Pages.Admin;

public sealed class BioModel(IBioService bio, IPhipesBlogLinks links) : PageModel
{
    [BindProperty] public string DisplayName { get; set; } = string.Empty;
    [BindProperty] public string? Headline { get; set; }
    [BindProperty] public string? AvatarUrl { get; set; }
    [BindProperty] public string? ContactEmail { get; set; }
    [BindProperty] public string? Location { get; set; }
    [BindProperty] public double? Latitude { get; set; }
    [BindProperty] public double? Longitude { get; set; }
    [BindProperty] public string? WebsiteUrl { get; set; }
    [BindProperty] public string? GithubUsername { get; set; }
    [BindProperty] public string SummaryMarkdown { get; set; } = string.Empty;

    public IReadOnlyList<BioEntry> Entries { get; private set; } = [];

    // Alta rápida de un hito.
    [BindProperty] public BioEntryKind NewKind { get; set; }
    [BindProperty] public string? NewTitle { get; set; }
    [BindProperty] public string? NewOrganization { get; set; }
    [BindProperty] public DateOnly NewStartDate { get; set; }
    [BindProperty] public DateOnly? NewEndDate { get; set; }
    [BindProperty] public bool NewIsCurrent { get; set; }

    public IEnumerable<BioEntryKind> Kinds => Enum.GetValues<BioEntryKind>();

    public async Task OnGetAsync(CancellationToken ct) => await LoadAsync(ct);

    public async Task<IActionResult> OnPostSaveProfileAsync(CancellationToken ct)
    {
        var profile = await bio.GetOrCreateProfileAsync(ct);
        profile.DisplayName = DisplayName;
        profile.Headline = Headline;
        profile.AvatarUrl = AvatarUrl;
        profile.ContactEmail = ContactEmail;
        profile.Location = Location;
        profile.Latitude = Latitude;
        profile.Longitude = Longitude;
        profile.WebsiteUrl = WebsiteUrl;
        profile.GithubUsername = GithubUsername;
        profile.SummaryMarkdown = SummaryMarkdown;
        await bio.SaveProfileAsync(profile, ct);
        return Redirect(links.AdminBio);
    }

    public async Task<IActionResult> OnPostAddEntryAsync(CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(NewTitle))
        {
            var profile = await bio.GetOrCreateProfileAsync(ct);
            await bio.SaveEntryAsync(new BioEntry
            {
                BioProfileId = profile.Id,
                Kind = NewKind,
                Title = NewTitle!,
                Organization = NewOrganization,
                StartDate = NewStartDate,
                EndDate = NewIsCurrent ? null : NewEndDate,
                IsCurrent = NewIsCurrent,
            }, ct);
        }
        return Redirect(links.AdminBio);
    }

    public async Task<IActionResult> OnPostDeleteEntryAsync(int entryId, CancellationToken ct)
    {
        await bio.DeleteEntryAsync(entryId, ct);
        return Redirect(links.AdminBio);
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        var profile = await bio.GetOrCreateProfileAsync(ct);
        DisplayName = profile.DisplayName;
        Headline = profile.Headline;
        AvatarUrl = profile.AvatarUrl;
        ContactEmail = profile.ContactEmail;
        Location = profile.Location;
        Latitude = profile.Latitude;
        Longitude = profile.Longitude;
        WebsiteUrl = profile.WebsiteUrl;
        GithubUsername = profile.GithubUsername;
        SummaryMarkdown = profile.SummaryMarkdown;
        Entries = profile.Entries.OrderByDescending(e => e.StartDate).ToList();
    }
}
