public class FilmService : IFilmService
{
    private readonly HttpClient _client;
    
    public FilmService(HttpClient client)
    {
        _client = client;
    }
            
    public async Task<IList<TmdbMovie>> GetPopularFilms(string url, CancellationToken token)
    {
        var response = await _client.GetAsync(url, token);

        var result = await response.Content.ReadFromJsonAsync<TmdbSearchResponse>(cancellationToken: token);

        return result?.Results ?? [];
    }
}