namespace ChampionshipOfBox.Models
{
    public class BoxerRating
    {
        public int Position { get; set; }
        public int BoxerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TotalFights { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int TotalRounds { get; set; }
        public int TotalRefereePoints { get; set; }
        public double RatingScore { get; set; }
    }
}