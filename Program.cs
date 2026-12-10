using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add services to the container.

builder.Services.AddDbContext<ArtsSectionDbContext>(options => 
    options.UseNpgsql(connectionString)
);

builder.Services.AddCors(option =>
{
    option.AddPolicy("AllowArtsSectionFrontend", policy =>
    {
        // ToDo: eventually need to switch to actual domain
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddScoped<IProfileRepo, ProfileRepo>();
builder.Services.AddScoped<IProfileService, ProfileService>();

builder.Services.AddHttpClient<IFilmService, FilmService>(client =>
{
    client.BaseAddress = new Uri("https://api.themoviedb.org/3/");
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
        "Bearer",
        builder.Configuration["Tmdb:ReadAccessToken"]
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// policy for communicating with frontend
app.UseCors("AllowArtsSectionFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
