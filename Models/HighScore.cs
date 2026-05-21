public class HighScore
{
    public int Id { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public int Score { get; set; }
    public int WaveReached { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}