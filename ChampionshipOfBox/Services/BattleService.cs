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
            battle = await _db.Battles.FindAsync(model.Id.Value);
            if (battle == null) return "Бій не знайдено.";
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
}