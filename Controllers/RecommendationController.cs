using A4_SongsMVC_MIST450.Data;
using A4_SongsMVC_MIST450.Models;
using A4_SongsMVC_MIST450.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace A4_SongsMVC_MIST450.Controllers
{
    public class RecommendationController : Controller
    {
        private readonly SongsDbContext _context;
        private readonly INOAAWeatherService _weatherService;
        private readonly ISongRecommendationService _songService;

        public RecommendationController(
            SongsDbContext context,
            INOAAWeatherService weatherService,
            ISongRecommendationService songService)
        {
            _context = context;
            _weatherService = weatherService;
            _songService = songService;
        }

        // GET: Recommendation/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: Recommendation/Results
        [HttpPost]
        public async Task<IActionResult> Results(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                ModelState.AddModelError(
                    "city",
                    "Please enter a city.");

                return View("Index");
            }

            try
            {
                // Step 1: Retrieve weather information
                WeatherData weather =
                    await _weatherService.GetWeatherAsync(city);

                // Step 2: Determine recommended genres
                List<string> genres =
                    _songService.GetRecommendedGenres(weather);

                // Step 3: Retrieve matching songs from LocalDB
                List<Song> songs = await _context.Songs
                    .Where(s => genres.Contains(s.Genre))
                    .ToListAsync();

                // Step 4: Build the ViewModel
                var viewModel = new RecommendationViewModel
                {
                    Weather = weather,
                    SelectedCity = city,
                    RecommendedGenres = genres,
                    RecommendedSongs = songs
                };

                // Step 5: Display results
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "city",
                    $"Unable to retrieve recommendations: {ex.Message}");

                return View("Index");
            }
        }

    }
}
