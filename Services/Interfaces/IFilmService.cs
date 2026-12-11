public interface IFilmService
{
    Task<IList<TmdbMovie>> GetPopularFilms(string url, CancellationToken token);
}