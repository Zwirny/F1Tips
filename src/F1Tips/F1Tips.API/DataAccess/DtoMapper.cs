using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;

namespace F1Tips.API.DataAccess;

/// <summary>
/// Turns models into DTOs and vice versa.
/// </summary>
public static class DtoMapper
{
    public static RaceDto ToDto(this Race race)
    {
        return new RaceDto
        {
            Id = race.Id,
            Name = race.Name,
            Location = race.Location,
            RaceDate = race.RaceDate,
            Season = race.Season,
            Round = race.Round
        };
    }

    public static RaceResultDto ToDto(this RaceResult raceResult)
    {
        return new RaceResultDto
        {
            Id = raceResult.Id,
            RaceId = raceResult.RaceId,
            RaceWinner = raceResult.RaceWinner,
            PodiumSecond = raceResult.PodiumSecond,
            PodiumThird = raceResult.PodiumThird,
            PolePosition = raceResult.PolePosition,
            FastestLap = raceResult.FastestLap,
            DnfDrivers = raceResult.DnfDrivers,
            ClassifiedDrivers = raceResult.ClassifiedDrivers,
            WorldChampion = raceResult.WorldChampion,
            ConstructorChampion = raceResult.ConstructorChampion,
        };
    }

    public static TipDto ToDto(this Tip tip)
    {
        return new TipDto
        {
            Id = tip.Id,
            UserId = tip.UserId,
            RaceId = tip.RaceId,
            RaceWinner = tip.RaceWinner,
            PolePosition = tip.PolePosition,
            FastestLap = tip.FastestLap,
            DnfDriver = tip.DnfDriver,
            SafetyCars = tip.SafetyCars,
        };
    }
    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Password = user.Password,
            Email = user.Email
        };
    }

    public static Race ToModel(this RaceDto raceDto)
    {
        return new Race
        {
            Id = raceDto.Id,
            Name = raceDto.Name,
            Location = raceDto.Location,
            RaceDate = raceDto.RaceDate,
            Season = raceDto.Season,
            Round = raceDto.Round
        };
    }

    public static RaceResult ToModel(this RaceResultDto raceResultDto)
    {
        return new RaceResult
        {
            Id = raceResultDto.Id,
            RaceId = raceResultDto.RaceId,
            RaceWinner = raceResultDto.RaceWinner,
            PodiumSecond = raceResultDto.PodiumSecond,
            PodiumThird = raceResultDto.PodiumThird,
            PolePosition = raceResultDto.PolePosition,
            FastestLap = raceResultDto.FastestLap,
            WorldChampion = raceResultDto.WorldChampion,
            ConstructorChampion = raceResultDto.ConstructorChampion,
        };
    }
    
    public static Tip ToModel(this TipDto tipDto)
    {
        return new Tip
        {
            Id = tipDto.Id,
            UserId = tipDto.UserId,
            RaceId = tipDto.RaceId,
            RaceWinner = tipDto.RaceWinner,
            PolePosition = tipDto.PolePosition,
            FastestLap = tipDto.FastestLap,
            DnfDriver = tipDto.DnfDriver,
            SafetyCars = tipDto.SafetyCars
        };
    }

    public static User ToModel(this User user)
    {
        return new User
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        };
    }
}
