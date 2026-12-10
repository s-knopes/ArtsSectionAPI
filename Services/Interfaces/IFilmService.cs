public interface IFilmService
{
    Task<List<TmdbMovie>> GetPopularFilms(string url, CancellationToken token);
}