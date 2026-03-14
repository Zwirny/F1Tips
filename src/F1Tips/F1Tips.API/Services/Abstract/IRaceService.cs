using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;

namespace F1Tips.API.Services.Abstract;

public interface IRaceService
{
    Race GetRaceById(int id);
    Task<IEnumerable<Race>> GetRaces();
    Task CreateRace(Race race);
    Task DeleteRace(int raceId);
    Task UpdateRace(int raceId, Race race);
}
