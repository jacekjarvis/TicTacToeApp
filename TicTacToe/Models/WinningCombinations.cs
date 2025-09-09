using System.Text.Json.Serialization;

namespace TicTacToe.Models;

public class WinningCombinations
{
    [JsonPropertyName("WINNING_COMBINATIONS")]
    public List<List<Square>>? Winnings { get; set; }
}
