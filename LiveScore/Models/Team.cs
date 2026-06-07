namespace LiveScore.Models;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = ""; // "Спартак"
    public string Slug { get; set; } = ""; // "spartak" (для URL)
    public string City { get; set; } = "";
    public string Stadium { get; set; } = "";
    public string Description { get; set; } = "";
}
