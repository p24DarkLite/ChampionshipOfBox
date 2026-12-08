using System.Diagnostics;
using ChampionshipOfBox.Models;
using ChampionshipOfBox.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChampionshipOfBox.Controllers
{
    public class HomeController : Controller
    {
        private readonly RatingService _ratingService;

        public HomeController(RatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetRatings(
            string? search = null,
            string? sortBy = "rating",
            int page = 1,
            int rows = 10)
        {
            var result = await _ratingService.GetLeaderboardPagedAsync(search, sortBy, page, rows);
            return Json(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}