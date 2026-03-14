using F1Tips.API.DataAccess;
using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;

namespace F1Tips.API.Services;

public class RaceResultService : IRaceResultService
{
    private readonly Db _db;

    public RaceResultService(Db db)
    {
        _db = db; 
    }

    public RaceResult GetRaceResultById(int raceId)
    {
        return _db.RaceResults.FirstOrDefault(r => r.Id == raceId);
    }

    public async Task<IEnumerable<RaceResult>> GetRaceResults()
    {
        return _db.RaceResults;
    }

    public async Task CreateRaceResult(RaceResult raceResult)
    {
        _db.RaceResults.Add(raceResult);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteRaceResult(int raceId)
    {
        _db.RaceResults.Remove(GetRaceResultById(raceId));
        await _db.SaveChangesAsync();
    }

    public async Task UpdateRaceResult(int raceResultId, RaceResultDto raceResultDto)
    {
        RaceResult result = GetRaceResultById(raceResultId);

        result.RaceId = raceResultDto.RaceId;
        result.RaceWinner = raceResultDto.RaceWinner;
        result.PodiumSecond = raceResultDto.PodiumSecond;
        result.PodiumThird = raceResultDto.PodiumThird;
        result.PolePosition = raceResultDto.PolePosition;
        result.FastestLap = raceResultDto.FastestLap;
        result.DnfDrivers = raceResultDto.DnfDrivers;
        result.ClassifiedDrivers = raceResultDto.ClassifiedDrivers;
        result.SafetyCars = raceResultDto.SafetyCars;
        result.SafetyCausedBy = raceResultDto.SafetyCausedBy;
        result.FastestPitstopTeam = raceResultDto.FastestPitstopTeam;
        result.WorldChampion = raceResultDto.WorldChampion;
        result.ConstructorChampion = raceResultDto.ConstructorChampion;

        await _db.SaveChangesAsync();
    }
}
