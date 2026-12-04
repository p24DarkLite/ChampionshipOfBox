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
        public async Task<IActionResult> Index(string? search, string? sortBy = "rating")
        {
            var ratingList = await _ratingService.GetLeaderboardAsync(search, sortBy);

            ViewBag.Search = search;
            ViewBag.SortBy = sortBy;

            return View(ratingList);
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