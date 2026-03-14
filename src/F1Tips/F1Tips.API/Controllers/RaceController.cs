using F1Tips.API.DataAccess;
using F1Tips.API.Services.Abstract;
using F1Tips.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace F1Tips.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RaceController : ControllerBase
{
    private readonly IRaceService _raceService;

    public RaceController(IRaceService raceService)
    {
        _raceService = raceService;
    }

    [HttpGet("{id}")]
    [Authorize(Roles = $"{Policies.User},{Policies.Admin}")]
    public async Task<ActionResult<RaceDto>> GetRaceById(int id)
    {
        return Ok(_raceService.GetRaceById(id));
    }

    [HttpGet]
    [Authorize(Roles = $"{Policies.User},{Policies.Admin}")]
    public async Task<ActionResult<IEnumerable<RaceDto>>> GetRaces()
    {
        return Ok(await _raceService.GetRaces());
    }

    [HttpPost]
    [Authorize(Roles = $"{Policies.Admin}")]
    public async Task<ActionResult> CreateRace(RaceDto raceDto)
    {
        await _raceService.CreateRace(raceDto.ToModel());
        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = $"{Policies.Admin}")]
    public async Task<ActionResult> DeleteRace(int id)
    {
        await _raceService.DeleteRace(id);
        return Ok();
    }

    /*
    [HttpPut("{id}")]
    [Authorize(Roles = $"{Policies.Admin}")]
    public async Task<ActionResult<RaceDto>>
    */
}
