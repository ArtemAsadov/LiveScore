namespace LiveScore.Models;

public class DynamicRoute
{
    public int Id { get; set; }
    public string SourceUrl { get; set; } = ""; // "/final-2024"
    public string TargetController { get; set; } = ""; // "Match"
    public string TargetAction { get; set; } = ""; // "Details"
    public string Parameters { get; set; } = ""; // JSON: {"id": 1}
}
