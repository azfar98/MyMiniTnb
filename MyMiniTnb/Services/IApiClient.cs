namespace MyMiniTnb.Services;

public interface IApiClient
{
    Task<HttpResponseMessage> GetAsync(string path);
    Task<HttpResponseMessage> PostJsonAsync<T>(string path, T body);
}
