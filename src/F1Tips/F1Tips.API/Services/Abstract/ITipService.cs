using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;

namespace F1Tips.API.Services;

public interface ITipService
{
    Tip GetTipById(int tipId);
    Task<IEnumerable<Tip>> GetTips();
    Task CreateTip(Tip tip);
    Task DeleteTip(int tipId);
    Task UpdateTip(int tipId, TipDto tipDto);
}