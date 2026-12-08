using ChampionshipOfBox.Data;
using ChampionshipOfBox.Models;
using Microsoft.EntityFrameworkCore;

namespace ChampionshipOfBox.Services;

public class BattleService
{
    private readonly AppDbContext _db;

    public BattleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<BattleFormViewModel?> GetByIdAsync(int id)
    {
        var battle = await _db.Battles
            .Include(x => x.WinnerBoxer)
            .Include(x => x.LoserBoxer)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (battle == null) return null;

        return new BattleFormViewModel
        {
            Id = battle.Id,
            Date = battle.Date,
            Rounds = battle.Rounds,
            WinnerName = battle.WinnerBoxer.Name,
            LoserName = battle.LoserBoxer.Name,
            RefereePoints = battle.RefereePoints
        };
    }

    public async Task<string?> SaveAsync(BattleFormViewModel model)
    {
        var winnerName = model.WinnerName.Trim();
        var loserName = model.LoserName.Trim();

        if (winnerName.Equals(loserName, StringComparison.OrdinalIgnoreCase))
            return "Боксер 1 і Боксер 2 не можуть бути однією особою.";

        var winner = await FindOrCreateBoxerAsync(winnerName);
        var loser = await FindOrCreateBoxerAsync(loserName);

        Battle battle;
        if (model.Id.HasValue)
        {
            var existingBattle = await _db.Battles.FindAsync(model.Id.Value);
            if (existingBattle == null) return "Бій не знайдено.";
            battle = existingBattle;
        }
        else
        {
            battle = new Battle();
            _db.Battles.Add(battle);
        }

        battle.Date = model.Date;
        battle.Rounds = model.Rounds;
        battle.WinnerBoxerId = winner.Id;
        battle.LoserBoxerId = loser.Id;
        battle.RefereePoints = model.RefereePoints;

        await _db.SaveChangesAsync();
        return null;
    }

    private async Task<Boxer> FindOrCreateBoxerAsync(string name)
    {
        var boxer = await _db.Boxers.FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower());
        if (boxer != null) return boxer;

        boxer = new Boxer { Name = name };
        _db.Boxers.Add(boxer);
        await _db.SaveChangesAsync();
        return boxer;
    }

    public async Task<PagedBattlesResultDto> GetBattlesPagedAsync(
        string? boxerName = null,
        string? result = null,
        int page = 1,
        int rows = 10,
        string? sidx = "id",
        string? sord = "asc")
    {
        page = page < 1 ? 1 : page;
        rows = rows < 1 ? 10 : rows;

        var query = _db.Battles
            .AsNoTracking()
            .Include(x => x.WinnerBoxer)
            .Include(x => x.LoserBoxer)
            .AsQueryable();

        var normalizedResult = result?.Trim().ToLower();
        if (!string.IsNullOrWhiteSpace(boxerName))
        {
            var search = boxerName.Trim().ToLower();

            query = normalizedResult switch
            {
                "winner" or "true" => query.Where(x => x.WinnerBoxer.Name.ToLower().Contains(search)),
                "loser" or "false" => query.Where(x => x.LoserBoxer.Name.ToLower().Contains(search)),
                _ => query.Where(x =>
                    x.WinnerBoxer.Name.ToLower().Contains(search) ||
                    x.LoserBoxer.Name.ToLower().Contains(search))
            };
        }

        var totalRecords = await query.CountAsync();
        var totalPages = totalRecords == 0 ? 1 : (int)Math.Ceiling(totalRecords / (double)rows);
        if (page > totalPages)
        {
            page = totalPages;
        }

        var isDesc = string.Equals(sord, "desc", StringComparison.OrdinalIgnoreCase);
        var sortField = sidx?.Trim().ToLower();

        query = (sortField, isDesc) switch
        {
            ("date", true) => query.OrderByDescending(x => x.Date).ThenByDescending(x => x.Id),
            ("date", false) => query.OrderBy(x => x.Date).ThenBy(x => x.Id),

            ("winner", true) => query.OrderByDescending(x => x.WinnerBoxer.Name).ThenByDescending(x => x.Id),
            ("winner", false) => query.OrderBy(x => x.WinnerBoxer.Name).ThenBy(x => x.Id),

            ("loser", true) => query.OrderByDescending(x => x.LoserBoxer.Name).ThenByDescending(x => x.Id),
            ("loser", false) => query.OrderBy(x => x.LoserBoxer.Name).ThenBy(x => x.Id),

            ("rounds", true) => query.OrderByDescending(x => x.Rounds).ThenByDescending(x => x.Id),
            ("rounds", false) => query.OrderBy(x => x.Rounds).ThenBy(x => x.Id),

            ("points", true) => query.OrderByDescending(x => x.RefereePoints).ThenByDescending(x => x.Id),
            ("points", false) => query.OrderBy(x => x.RefereePoints).ThenBy(x => x.Id),

            (_, true) => query.OrderByDescending(x => x.Id),
            _ => query.OrderBy(x => x.Id)
        };

        var items = await query
            .Skip((page - 1) * rows)
            .Take(rows)
            .Select(x => new BattleRowDto
            {
                Id = x.Id,
                DateStr = x.Date.ToString("dd.MM.yyyy HH:mm"),
                Rounds = x.Rounds,
                WinnerName = x.WinnerBoxer.Name,
                LoserName = x.LoserBoxer.Name,
                RefereePoints = x.RefereePoints
            })
            .ToListAsync();

        return new PagedBattlesResultDto
        {
            Page = page,
            Total = totalPages,
            Records = totalRecords,
            Rows = items
        };
    }
}

public class PagedBattlesResultDto
{
    public int Page { get; set; }
    public int Total { get; set; }
    public int Records { get; set; }
    public List<BattleRowDto> Rows { get; set; } = new();
}

public class BattleRowDto
{
    public int Id { get; set; }
    public string DateStr { get; set; } = string.Empty;
    public int Rounds { get; set; }
    public string WinnerName { get; set; } = string.Empty;
    public string LoserName { get; set; } = string.Empty;
    public int RefereePoints { get; set; }
}