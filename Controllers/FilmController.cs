using Microsoft.AspNetCore.Mvc;

[ApiController]
public class FilmController : ControllerBase
{
    IFilmService _filmService;
    public FilmController(IFilmService filmService)
    {
        _filmService = filmService;
    }
    
    [HttpGet]
    [Route("api/film/popular")]
    public async Task<IList<TmdbMovie>> GetPopularFilms(CancellationToken token = default)
    {
        var url = $"https://api.themoviedb.org/3/search/movie?query=pulp";

        Console.WriteLine("IN HERE THE FILM METHOD");

        return await _filmService.GetPopularFilms(url, token);
    }
}