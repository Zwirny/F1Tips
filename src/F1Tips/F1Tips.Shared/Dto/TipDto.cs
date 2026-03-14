namespace F1Tips.Shared.Dto;

public class TipDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RaceId { get; set; }

    public string RaceWinner { get; set; }
    public string PolePosition { get; set; }
    public string FastestLap { get; set; }
    public string DnfDriver { get; set; }

    public int SafetyCars { get; set; }

    public DateTime SubmittedAt { get; set; }
}
