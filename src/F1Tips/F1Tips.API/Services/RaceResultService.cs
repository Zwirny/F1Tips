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

    public async Task UpdateRaceResult(int raceResultId, RaceResult raceResult)
    {
        RaceResult existingRaceResult = GetRaceResultById(raceResultId);

        if (existingRaceResult == null)
        {
            throw new Exception($"RaceResult mit ID {raceResultId} wurde nicht gefunden.");
        }

        _db.Entry(existingRaceResult).CurrentValues.SetValues(raceResult);

        await _db.SaveChangesAsync();
    }
}
