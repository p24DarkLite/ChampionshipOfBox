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
        var b = await _db.Battles
            .Include(x => x.WinnerBoxer)
            .Include(x => x.LoserBoxer)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (b == null) return null;

        return new BattleFormViewModel
        {
            Id = b.Id,
            Date = b.Date,
            Rounds = b.Rounds,
            WinnerName = b.WinnerBoxer.Name,
            LoserName = b.LoserBoxer.Name,
            RefereePoints = b.RefereePoints
        };
    }

    public async Task<string?> SaveAsync(BattleFormViewModel model)
    {
        var wName = model.WinnerName.Trim();
        var lName = model.LoserName.Trim();

        if (wName.Equals(lName, StringComparison.OrdinalIgnoreCase))
            return "Боксер 1 і Боксер 2 не можуть бути однією особою.";

        var winner = await FindOrCreateBoxerAsync(wName);
        var loser = await FindOrCreateBoxerAsync(lName);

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
    public async Task<List<BiyRjadokDto>> OtrymatyBoiAsync(string? imyaBoksera = null, string? rezultat = null)
    {
        var zapyt = _db.Battles
            .Include(x => x.WinnerBoxer)
            .Include(x => x.LoserBoxer)
            .AsQueryable();
        var normRezultat = rezultat?.Trim().ToLower();
        if (!string.IsNullOrWhiteSpace(imyaBoksera))
        {
            var poshuk = imyaBoksera.Trim().ToLower();

            zapyt = normRezultat switch
            {
                "winner" or "true" => zapyt.Where(x => x.WinnerBoxer.Name.ToLower().Contains(poshuk)),
                "loser" or "false" => zapyt.Where(x => x.LoserBoxer.Name.ToLower().Contains(poshuk)),
                _ => zapyt.Where(x =>
                    x.WinnerBoxer.Name.ToLower().Contains(poshuk) ||
                    x.LoserBoxer.Name.ToLower().Contains(poshuk))
            };
        }
        return await zapyt
            .OrderBy(x => x.Id)
            .Select(x => new BiyRjadokDto
            {
                Id = x.Id,
                DataStr = x.Date.ToString("dd.MM.yyyy HH:mm"),
                Rounds = x.Rounds,
                PeremozhetsName = x.WinnerBoxer.Name,
                SupernykName = x.LoserBoxer.Name,
                RefereePoints = x.RefereePoints
            })
            .ToListAsync();
    }
}
public class BiyRjadokDto
{
    public int Id { get; set; }
    public string DataStr { get; set; } = string.Empty;
    public int Rounds { get; set; }
    public string PeremozhetsName { get; set; } = string.Empty;
    public string SupernykName { get; set; } = string.Empty;
    public int RefereePoints { get; set; }
}