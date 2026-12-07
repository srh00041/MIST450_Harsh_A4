using A4_SongsMVC_MIST450.Data;
using A4_SongsMVC_MIST450.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace A4_SongsMVC_MIST450.Controllers
{
    public class SongController : Controller
    {
        private SongsDbContext _context;

            public SongController(SongsDbContext context)
            {
                _context = context;
            }

        

        public IActionResult Index(
            string? searchTerm,
            string? artistName,
            int? releasedAfter,
            int? releasedBefore,
            string? Genre,
            int? minLength,
            int? maxLength,
            string? sortOrder)
        {
            var songs = _context.Songs.AsQueryable();

            // -------------------------
            // EXISTING SEARCH/FILTERS
            // -------------------------

            if (!string.IsNullOrEmpty(searchTerm))
            {
                songs = songs.Where(s => s.Title.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(artistName))
            {
                songs = songs.Where(s => s.Artist.Contains(artistName));
            }

            if (releasedAfter.HasValue)
            {
                songs = songs.Where(s => s.ReleaseYear >= releasedAfter.Value);
            }

            if (releasedBefore.HasValue)
            {
                songs = songs.Where(s => s.ReleaseYear <= releasedBefore.Value);
            }

            if (!string.IsNullOrEmpty(Genre))
            {
                songs = songs.Where(s => s.Genre.Contains(Genre));
            }

            if (minLength.HasValue)
            {
                songs = songs.Where(s => s.Length >= minLength.Value);
            }

            if (maxLength.HasValue)
            {
                songs = songs.Where(s => s.Length <= maxLength.Value);
            }

            // -------------------------
            // NEW SORTING FUNCTIONALITY
            // -------------------------

            switch (sortOrder)
            {
                // Song Title
                case "title_asc":
                    songs = songs.OrderBy(s => s.Title);
                    break;

                case "title_desc":
                    songs = songs.OrderByDescending(s => s.Title);
                    break;

                // Artist
                case "artist_asc":
                    songs = songs.OrderBy(s => s.Artist);
                    break;

                case "artist_desc":
                    songs = songs.OrderByDescending(s => s.Artist);
                    break;

                // Release Year
                case "year_asc":
                    songs = songs.OrderBy(s => s.ReleaseYear);
                    break;

                case "year_desc":
                    songs = songs.OrderByDescending(s => s.ReleaseYear);
                    break;

                // Genre
                case "genre_asc":
                    songs = songs.OrderBy(s => s.Genre);
                    break;

                case "genre_desc":
                    songs = songs.OrderByDescending(s => s.Genre);
                    break;

                // Song Length
                case "length_asc":
                    songs = songs.OrderBy(s => s.Length);
                    break;

                case "length_desc":
                    songs = songs.OrderByDescending(s => s.Length);
                    break;
            }

            // -------------------------
            // REMEMBER USER SELECTIONS
            // -------------------------

            ViewData["searchTerm"] = searchTerm;
            ViewData["artistName"] = artistName;
            ViewData["releasedAfter"] = releasedAfter;
            ViewData["releasedBefore"] = releasedBefore;
            ViewData["Genre"] = Genre;
            ViewData["minLength"] = minLength;
            ViewData["maxLength"] = maxLength;
            ViewData["sortOrder"] = sortOrder;

            return View(songs.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            [Bind("Title,Artist,ReleaseYear,Genre")] Song newSong,
            string lengthText)
        {
            if (!TimeSpan.TryParseExact(
                lengthText,
                @"m\:ss",
                CultureInfo.InvariantCulture,
                out var songLength) ||
                songLength.TotalSeconds < 0 ||
                songLength.TotalSeconds > int.MaxValue)
            {
                ModelState.AddModelError("Length", "Enter a valid song length, such as 3:34.");
                return View(newSong);
            }

            newSong.Length = (int)songLength.TotalSeconds;

            ModelState.Remove(nameof(Song.Length));

            if (ModelState.IsValid)
            {
                _context.Songs.Add(newSong);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(newSong);
        }


        public IActionResult Details(int id)
        {
            var retrievedSong = _context.Songs.Find(id);

            return View(retrievedSong);
        }

        public IActionResult Edit(int id)
        {
            var retrievedSong = _context.Songs.Find(id);

            return View(retrievedSong);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(
            int id,
            [Bind("Id,Title,Artist,ReleaseYear,Genre")] Song updatedSong,
            string lengthText)
        {
            // Convert MM:SS into total seconds
            if (TimeSpan.TryParseExact(
                lengthText,
                @"m\:ss",
                System.Globalization.CultureInfo.InvariantCulture,
                out TimeSpan songLength)
                && songLength.TotalSeconds >= 0
                && songLength.TotalSeconds <= int.MaxValue)
            {
                updatedSong.Length = (int)songLength.TotalSeconds;
            }
            else
            {
                ModelState.AddModelError(
                    "Length",
                    "Enter a valid song length, such as 3:34.");
            }

            // Remove any validation errors caused by Length not
            // being directly bound to the Song model.
            ModelState.Remove("Length");

            // Validate the song length and other model properties
            if (TimeSpan.TryParseExact(
                lengthText,
                @"m\:ss",
                System.Globalization.CultureInfo.InvariantCulture,
                out songLength)
                && songLength.TotalSeconds >= 0
                && songLength.TotalSeconds <= int.MaxValue)
            {
                updatedSong.Length = (int)songLength.TotalSeconds;

                if (TryValidateModel(updatedSong))
                {
                    _context.Songs.Update(updatedSong);
                    _context.SaveChanges();

                    return RedirectToAction("Index");
                }
            }
            else
            {
                ModelState.AddModelError(
                    "Length",
                    "Enter a valid song length, such as 3:34.");
            }

            return View(updatedSong);
        }


        public IActionResult Delete(int id)
        {
            Song retrievedSong = _context.Songs.Find(id);

            return View(retrievedSong);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int id)
        {
            var sg = _context.Songs.Find(id);

            _context.Songs.Remove(sg);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
