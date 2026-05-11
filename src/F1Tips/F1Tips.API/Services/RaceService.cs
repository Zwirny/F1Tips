using F1Tips.API.DataAccess;
using F1Tips.API.DataAccess.Model;
using F1Tips.API.Services.Abstract;
using F1Tips.Shared.Dto;

namespace F1Tips.API.Services;

public class RaceService : IRaceService
{
    private readonly Db _db;

    public RaceService(Db db)
    {
        _db = db; 
    }

    public Race GetRaceById(int id)
    {
        return _db.Races.First(r => r.Id == id);
    }

    public async Task<IEnumerable<Race>> GetRaces()
    {
        return _db.Races;
    }

    public async Task CreateRace(Race race)
    { 
        _db.Races.Add(race);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteRace(int raceId)
    {
        _db.Races.Remove(GetRaceById(raceId));
        await _db.SaveChangesAsync();
    }

    public async Task UpdateRace(int raceId, Race race)
    {
        Race existingRace = GetRaceById(raceId);

        if (existingRace == null)
        {
            throw new Exception($"Race mit ID {raceId} wurde nicht gefunden.");
        }

        _db.Entry(existingRace).CurrentValues.SetValues(race);

        await _db.SaveChangesAsync();
    }
}
