using Shared.Rest.IssueBoard.DTOs;
using System.Net.Http.Json;

namespace Net10.Razor.Rest.IssueBoard.Services;

public class IssueApiService
{
    private readonly HttpClient _httpClient;

    public IssueApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<IssueDto>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<IssueDto>>("api/issues") ?? [];
    }

    public async Task<IssueDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<IssueDto>($"api/issues/{id}");
    }

    public async Task<IssueDto?> CreateAsync(CreateIssueDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/issues", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IssueDto>();
    }

    public async Task<IssueDto?> UpdateAsync(int id, UpdateIssueDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/issues/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IssueDto>();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/issues/{id}");
        response.EnsureSuccessStatusCode();
    }
}
