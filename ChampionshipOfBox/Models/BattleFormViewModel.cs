using System.ComponentModel.DataAnnotations;

namespace ChampionshipOfBox.Models;

public class BattleFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Вкажіть дату і час")]
    [Display(Name = "Дата та час")]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Вкажіть кількість раундів")]
    [Range(1, 20, ErrorMessage = "Від 1 до 20 раундів")]
    [Display(Name = "Кількість раундів")]
    public int Rounds { get; set; }

    [Required(ErrorMessage = "Вкажіть переможця")]
    [StringLength(150)]
    [Display(Name = "Боксер 1 (Переможець)")]
    public string WinnerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть другого боксера")]
    [StringLength(150)]
    [Display(Name = "Боксер 2")]
    public string LoserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть бали судді")]
    [Range(0, 500, ErrorMessage = "Від 0 до 500 балів")]
    [Display(Name = "Бали судді")]
    public int RefereePoints { get; set; }
}