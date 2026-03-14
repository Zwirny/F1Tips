namespace F1Tips.Shared.Dto;

public class RaceDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public DateTime RaceDate { get; set; }
    public int Season { get; set; }
    public int Round { get; set; }
}
