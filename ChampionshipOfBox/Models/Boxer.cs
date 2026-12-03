using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChampionshipOfBox.Models;

public class Boxer
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [InverseProperty(nameof(Battle.WinnerBoxer))]
    public ICollection<Battle> WonBattles { get; set; } = new List<Battle>();

    [InverseProperty(nameof(Battle.LoserBoxer))]
    public ICollection<Battle> LostBattles { get; set; } = new List<Battle>();
}