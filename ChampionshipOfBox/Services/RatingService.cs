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

            var list = new List<BoxerRating>();

            foreach (var b in boxers)
            {
                var won = fights.Where(f => f.WinnerBoxerId == b.Id).ToList();
                var lost = fights.Where(f => f.LoserBoxerId == b.Id).ToList();

                int winsCount = won.Count;
                int lossesCount = lost.Count;
                int rounds = won.Sum(x => x.Rounds) + lost.Sum(x => x.Rounds);
                int points = won.Sum(x => x.RefereePoints);

                // Формула рейтингу: перемоги + суддівські бали - поразки
                double score = (winsCount * 10) + (points * 0.5) - (lossesCount * 3);

                list.Add(new BoxerRating
                {
                    BoxerId = b.Id,
                    Name = b.Name,
                    TotalFights = winsCount + lossesCount,
                    Wins = winsCount,
                    Losses = lossesCount,
                    TotalRounds = rounds,
                    TotalRefereePoints = points,
                    RatingScore = Math.Round(score, 1)
                });
            }

            if (!string.IsNullOrWhiteSpace(searchName))
            {
                var q = searchName.Trim().ToLower();
                list = list.Where(x => x.Name.ToLower().Contains(q)).ToList();
            }

            list = sortBy switch
            {
                "wins" => list.OrderByDescending(x => x.Wins).ThenByDescending(x => x.RatingScore).ToList(),
                "points" => list.OrderByDescending(x => x.TotalRefereePoints).ThenByDescending(x => x.Wins).ToList(),
                "fights" => list.OrderByDescending(x => x.TotalFights).ThenByDescending(x => x.RatingScore).ToList(),
                _ => list.OrderByDescending(x => x.RatingScore).ThenByDescending(x => x.Wins).ToList()
            };

            for (int i = 0; i < list.Count; i++)
            {
                list[i].Position = i + 1;
            }

            return list;
        }
    }
}