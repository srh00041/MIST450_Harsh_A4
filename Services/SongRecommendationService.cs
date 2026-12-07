using A4_SongsMVC_MIST450.Models;

namespace A4_SongsMVC_MIST450.Services
{
    public class SongRecommendationService : ISongRecommendationService
    {

        public List<string> GetRecommendedGenres(WeatherData weather)
        {
            var genres = new List<string>();

            string condition = (weather.WeatherCondition ?? "").ToLowerInvariant();

            // Rainy weather
            if (condition.Contains("rain") ||
                condition.Contains("shower") ||
                condition.Contains("drizzle"))
            {
                genres.AddRange(new[]
                {
                    "Jazz",
                    "Classical"
                });
            }

            // Snowy weather
            else if (condition.Contains("snow") ||
                     condition.Contains("sleet"))
            {
                genres.AddRange(new[]
                {
                    "Classical",
                    "Country"
                });
            }

            // Stormy weather
            else if (condition.Contains("storm") ||
                     condition.Contains("thunder"))
            {
                genres.AddRange(new[]
                {
                    "Rock",
                    "Hip-Hop"
                });
            }

            // Sunny or clear weather
            else if (condition.Contains("sun") ||
                     condition.Contains("clear"))
            {
                genres.AddRange(new[]
                {
                    "Pop",
                    "Country"
                });
            }

            // Cloudy weather
            else if (condition.Contains("cloud") ||
                     condition.Contains("overcast"))
            {
                genres.AddRange(new[]
                {
                    "Jazz",
                    "Rock"
                });
            }

            // Default recommendation
            else
            {
                genres.AddRange(new[]
                {
                    "Pop",
                    "Jazz",
                    "Country"
                });
            }

            // Additional temperature-based recommendations
            if (weather.Temperature >= 90)
            {
                genres.Add("Pop");
                genres.Add("Hip-Hop");
            }
            else if (weather.Temperature <= 32)
            {
                genres.Add("Classical");
                genres.Add("Country");
            }

            return genres.Distinct().ToList();
        }


    }
}
