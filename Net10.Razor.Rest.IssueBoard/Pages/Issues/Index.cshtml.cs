using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Net10.Razor.Rest.IssueBoard.Services;
using Shared.Rest.IssueBoard.DTOs;

namespace Net10.Razor.Rest.IssueBoard.Pages.Issues;

public class IndexModel : PageModel
{
    private readonly IssueApiService _apiService;

    public IndexModel(IssueApiService apiService)
    {
        _apiService = apiService;
    }

    public List<IssueDto> Issues { get; set; } = [];
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Issues = await _apiService.GetAllAsync();
        }
        catch
        {
            ErrorMessage = "課題一覧の取得に失敗しました。";
        }
    }
}
