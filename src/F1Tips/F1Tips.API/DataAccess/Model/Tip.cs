using System.ComponentModel.DataAnnotations.Schema;

namespace F1Tips.API.DataAccess.Model;

public class Tip
{
    public int Id { get; set; }
    public int UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User User { get; set; }

    public int RaceId { get; set; }
    [ForeignKey(nameof(RaceId))]
    public Race Race { get; set; }

    public string RaceWinner { get; set; }
    public string PolePosition { get; set; }
    public string FastestLap { get; set; }
    public string DnfDriver { get; set; }

    public int SafetyCars { get; set; }

    public DateTime SubmittedAt { get; set; }
}
