using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;

namespace F1Tips.API.Services;

public interface IRaceResultService
{
    RaceResult GetRaceResultById(int raceId);
    Task<IEnumerable<RaceResult>> GetRaceResults();
    Task CreateRaceResult(RaceResult raceResult);
    Task DeleteRaceResult(int raceId);
    Task UpdateRaceResult(int raceResultId, RaceResultDto raceResultDto);
}