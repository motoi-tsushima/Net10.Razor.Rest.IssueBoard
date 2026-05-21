using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Net10.Razor.Rest.IssueBoard.Services;
using Shared.Rest.IssueBoard.DTOs;

namespace Net10.Razor.Rest.IssueBoard.Pages.Issues;

public class EditModel : PageModel
{
    private readonly IssueApiService _apiService;

    public EditModel(IssueApiService apiService)
    {
        _apiService = apiService;
    }

    public IssueDto? Issue { get; set; }

    [BindProperty]
    public UpdateIssueDto Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public List<SelectListItem> StatusOptions { get; set; } = Enum.GetValues<IssueStatus>()
        .Select(s => new SelectListItem(s.ToString(), ((int)s).ToString()))
        .ToList();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            Issue = await _apiService.GetByIdAsync(id);
            if (Issue is null) return NotFound();

            Input = new UpdateIssueDto
            {
                Category = Issue.Category,
                Title = Issue.Title,
                Description = Issue.Description,
                Status = Issue.Status,
                Resolution = Issue.Resolution,
                ResolverName = Issue.ResolverName,
            };
        }
        catch
        {
            ErrorMessage = "課題の取得に失敗しました。";
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            Issue = await _apiService.GetByIdAsync(id);
            return Page();
        }

        try
        {
            await _apiService.UpdateAsync(id, Input);
            return RedirectToPage("Detail", new { id });
        }
        catch
        {
            ErrorMessage = "課題の更新に失敗しました。";
            Issue = await _apiService.GetByIdAsync(id);
            return Page();
        }
    }
}
