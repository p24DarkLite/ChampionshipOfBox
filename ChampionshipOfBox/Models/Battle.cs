using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChampionshipOfBox.Models;

public class Battle
{
    public int Id { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Range(1, 20)]
    public int Rounds { get; set; }

    [Required]
    public int WinnerBoxerId { get; set; }

    [ForeignKey(nameof(WinnerBoxerId))]
    public Boxer WinnerBoxer { get; set; } = null!;

    [Required]
    public int LoserBoxerId { get; set; }

    [ForeignKey(nameof(LoserBoxerId))]
    public Boxer LoserBoxer { get; set; } = null!;

    [Range(0, 500)]
    public int RefereePoints { get; set; }
}