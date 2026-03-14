using F1Tips.API.DataAccess;
using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;
using F1Tips.API.Services.Abstract;

namespace F1Tips.API.Services;

public class TipService : ITipService
{
    private readonly Db _db;

    public TipService(Db db)
    {
        _db = db; 
    }

    public Tip GetTipById(int tipId)
    {
        return _db.Tips.FirstOrDefault(r => r.Id == tipId);
    }

    public async Task<IEnumerable<Tip>> GetTips()
    {
        return _db.Tips;
    }

    public async Task CreateTip(Tip tip)
    {
        _db.Tips.Add(tip);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteTip(int tipId)
    {
        _db.Remove(GetTipById(tipId));
        await _db.SaveChangesAsync();
    }

    public async Task UpdateTip(int tipId, TipDto tipDto)
    {
        Tip tip = GetTipById(tipId);

        tip.UserId = tipDto.UserId;
        tip.RaceId = tipDto.RaceId;
        tip.RaceWinner = tipDto.RaceWinner;
        tip.PolePosition = tipDto.PolePosition;
        tip.FastestLap = tipDto.FastestLap;
        tip.DnfDriver = tipDto.DnfDriver;
        tip.SafetyCars = tipDto.SafetyCars;
        tip.SubmittedAt = tipDto.SubmittedAt;

        await _db.SaveChangesAsync();
    }
}
