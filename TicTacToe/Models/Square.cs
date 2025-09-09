using System.Text.Json.Serialization;

namespace TicTacToe.Models;

public struct Square
{
    [JsonPropertyName("row")]
    public int Row { get; set; }
    [JsonPropertyName("column")]
    public int Column { get; set; }

}
