using F1Tips.API.DataAccess;
using F1Tips.API.Services;
using F1Tips.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace F1Tips.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TipController : ControllerBase
{
    private readonly ITipService _tipService;

    public TipController(ITipService tipService)
    {
        _tipService = tipService;
    }

    [HttpGet("{id}")]
    [Authorize(Roles = $"{Policies.User},{Policies.Admin}")]
    public async Task<ActionResult<TipDto>> GetTipById(int id)
    {
        return Ok(_tipService.GetTipById(id));
    }

    [HttpGet]
    [Authorize(Roles = $"{Policies.User},{Policies.Admin}")]
    public async Task<ActionResult<IEnumerable<TipDto>>> GetTips()
    {
        return Ok(await _tipService.GetTips());
    }

    [HttpPost]
    [Authorize(Roles = $"{Policies.Admin}")]
    public async Task<ActionResult> CreateRace(TipDto tipDto)
    {
        await _tipService.CreateTip(tipDto.ToModel());
        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = $"{Policies.Admin}")]
    public async Task<ActionResult> DeleteTip(int id)
    {
        await _tipService.DeleteTip(id);
        return Ok();
    }

    /*
    [HttpPut("{id}")]
    [Authorize(Roles = $"{Policies.Admin}")]
    public async Task<ActionResult<RaceDto>>
    */
}
