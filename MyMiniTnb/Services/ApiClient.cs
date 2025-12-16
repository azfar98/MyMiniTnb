using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MyMiniTnb.Services;

public class ApiClient : IApiClient
{
    private readonly HttpClient _http;
    private readonly IAuthService _auth;

    public ApiClient(HttpClient http, IAuthService auth)
    {
        _http = http;
        _auth = auth;
    }

    private async Task AttachTokenAsync()
    {
        var token = await _auth.GetTokenAsync();
        _http.DefaultRequestHeaders.Authorization = null;

        if (!string.IsNullOrWhiteSpace(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<HttpResponseMessage> GetAsync(string path)
    {
        await AttachTokenAsync();
        return await _http.GetAsync(path);
    }

    public async Task<HttpResponseMessage> PostJsonAsync<T>(string path, T body)
    {
        await AttachTokenAsync();
        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        return await _http.PostAsync(path, content);
    }
}
