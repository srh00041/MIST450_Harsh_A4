using A4_SongsMVC_MIST450.Models;

namespace A4_SongsMVC_MIST450.Services
{
    public interface ISongRecommendationService
    {
        List<string> GetRecommendedGenres(WeatherData weather);
    }
}
