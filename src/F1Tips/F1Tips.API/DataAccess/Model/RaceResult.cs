using System.ComponentModel.DataAnnotations.Schema;

namespace F1Tips.API.DataAccess.Model;

public class RaceResult
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    [ForeignKey(nameof(RaceId))]
    public Race Race { get; set; }

    public string RaceWinner { get; set; }
    public string PodiumSecond { get; set; }
    public string PodiumThird { get; set; }
    public string PolePosition { get; set; }
    public string FastestLap { get; set; }

    public string DnfDrivers { get; set; }
    public string ClassifiedDrivers { get; set; }

    public int SafetyCars { get; set; }
    public string SafetyCausedBy { get; set; }

    public string FastestPitstopTeam { get; set; }

    public string WorldChampion { get; set; }
    public string ConstructorChampion { get; set; }
}