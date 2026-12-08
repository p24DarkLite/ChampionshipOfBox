using ChampionshipOfBox.Data;
using ChampionshipOfBox.Models;
using Microsoft.EntityFrameworkCore;

namespace ChampionshipOfBox.Services
{
    public class RatingService
    {
        private readonly AppDbContext _db;

        public RatingService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<BoxerRating>> GetLeaderboardAsync(string? searchName = null, string? sortBy = "rating")
        {
            var boxers = await _db.Boxers.AsNoTracking().ToListAsync();
            var fights = await _db.Battles.AsNoTracking().ToListAsync();

            var leaderboard = new List<BoxerRating>();

            foreach (var boxer in boxers)
            {
                var wonFights = fights.Where(f => f.WinnerBoxerId == boxer.Id).ToList();
                var lostFights = fights.Where(f => f.LoserBoxerId == boxer.Id).ToList();

                int winsCount = wonFights.Count;
                int lossesCount = lostFights.Count;
                int totalRounds = wonFights.Sum(x => x.Rounds) + lostFights.Sum(x => x.Rounds);
                int refereePoints = wonFights.Sum(x => x.RefereePoints);

                double score = (winsCount * 10) + (refereePoints * 0.5) - (lossesCount * 3);

                leaderboard.Add(new BoxerRating
                {
                    BoxerId = boxer.Id,
                    Name = boxer.Name,
                    TotalFights = winsCount + lossesCount,
                    Wins = winsCount,
                    Losses = lossesCount,
                    TotalRounds = totalRounds,
                    TotalRefereePoints = refereePoints,
                    RatingScore = Math.Round(score, 1)
                });
            }

            leaderboard = sortBy switch
            {
                "wins" => leaderboard.OrderByDescending(x => x.Wins).ThenByDescending(x => x.RatingScore).ToList(),
                "points" => leaderboard.OrderByDescending(x => x.TotalRefereePoints).ThenByDescending(x => x.Wins).ToList(),
                "fights" => leaderboard.OrderByDescending(x => x.TotalFights).ThenByDescending(x => x.RatingScore).ToList(),
                _ => leaderboard.OrderByDescending(x => x.RatingScore).ThenByDescending(x => x.Wins).ToList()
            };

            for (int i = 0; i < leaderboard.Count; i++)
            {
                leaderboard[i].Position = i + 1;
            }

            if (!string.IsNullOrWhiteSpace(searchName))
            {
                var query = searchName.Trim().ToLower();
                leaderboard = leaderboard.Where(x => x.Name.ToLower().Contains(query)).ToList();
            }

            return leaderboard;
        }

        public async Task<PagedRatingResultDto> GetLeaderboardPagedAsync(
            string? searchName = null,
            string? sortBy = "rating",
            int page = 1,
            int rows = 10)
        {
            page = page < 1 ? 1 : page;
            rows = rows < 1 ? 10 : rows;

            var filtered = await GetLeaderboardAsync(searchName, sortBy);

            var totalRecords = filtered.Count;
            var totalPages = totalRecords == 0 ? 1 : (int)Math.Ceiling(totalRecords / (double)rows);
            if (page > totalPages)
            {
                page = totalPages;
            }

            var items = filtered
                .Skip((page - 1) * rows)
                .Take(rows)
                .ToList();

            return new PagedRatingResultDto
            {
                Page = page,
                Total = totalPages,
                Records = totalRecords,
                Rows = items
            };
        }
    }

    public class PagedRatingResultDto
    {
        public int Page { get; set; }
        public int Total { get; set; }
        public int Records { get; set; }
        public List<BoxerRating> Rows { get; set; } = new();
    }
}