using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Net10.Razor.Rest.IssueBoard.Services;
using Shared.Rest.IssueBoard.DTOs;

namespace Net10.Razor.Rest.IssueBoard.Pages.Issues;

public class DeleteModel : PageModel
{
    private readonly IssueApiService _apiService;

    public DeleteModel(IssueApiService apiService)
    {
        _apiService = apiService;
    }

    public IssueDto? Issue { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            Issue = await _apiService.GetByIdAsync(id);
            if (Issue is null) return NotFound();
        }
        catch
        {
            ErrorMessage = "課題の取得に失敗しました。";
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            await _apiService.DeleteAsync(id);
            return RedirectToPage("Index");
        }
        catch
        {
            ErrorMessage = "課題の削除に失敗しました。";
            Issue = await _apiService.GetByIdAsync(id);
            return Page();
        }
    }
}
