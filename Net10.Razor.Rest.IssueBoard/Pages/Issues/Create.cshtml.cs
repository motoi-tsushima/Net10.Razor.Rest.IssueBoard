using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Net10.Razor.Rest.IssueBoard.Services;
using Shared.Rest.IssueBoard.DTOs;

namespace Net10.Razor.Rest.IssueBoard.Pages.Issues;

public class CreateModel : PageModel
{
    private readonly IssueApiService _apiService;

    public CreateModel(IssueApiService apiService)
    {
        _apiService = apiService;
    }

    [BindProperty]
    public CreateIssueDto Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        try
        {
            await _apiService.CreateAsync(Input);
            return RedirectToPage("Index");
        }
        catch
        {
            ErrorMessage = "課題の登録に失敗しました。";
            return Page();
        }
    }
}
