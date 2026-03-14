namespace F1Tips.API.DataAccess.Model;

public class Race
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public DateTime RaceDate { get; set; }
    public int Season { get; set; }
    public int Round { get; set; }
}
