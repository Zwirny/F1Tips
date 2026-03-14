using F1Tips.API.DataAccess;
using F1Tips.API.Services;
using F1Tips.API.Services.Abstract;
using F1Tips.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace F1Tips.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RaceResultController : ControllerBase
{
    private readonly IRaceResultService _raceResultService;

    public RaceResultController(IRaceResultService raceResultService)
    {
        _raceResultService = raceResultService;
    }

    [HttpGet("{id}")]
    [Authorize(Roles = $"{Policies.User},{Policies.Admin}")]
    public async Task<ActionResult<RaceResultDto>> GetRaceResultById(int id)
    {
        return Ok(_raceResultService.GetRaceResultById(id));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = $"{Policies.User},{Policies.Admin}")]
    public async Task<ActionResult<RaceResultDto>> GetRaceResults(int id)
    {
        return Ok(_raceResultService.GetRaceResults());
    }

    [HttpPost]
    [Authorize(Roles = $"{Policies.User}, {Policies.Admin}")]
    public async Task<ActionResult> CreateRaceResult(RaceResultDto raceResultDto)
    {
        await _raceResultService.CreateRaceResult(raceResultDto.ToModel());
        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = $"{Policies.User}, {Policies.Admin}")]
    public async Task<ActionResult> DeleteRaceResult(int id)
    {
        await _raceResultService.DeleteRaceResult(id);
        return Ok();
    }

    /*
    [HttpPut("{id}")]
    [Authorize(Roles = $"{Policies.Admin}")]
    public async Task<ActionResult<RaceDto>>
    */
}
