using HybridWash.Services.DTOs.Loyalty;
using HybridWash.Services.DTOs;
using HybridWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HybridWash_BE_API.Controllers;

[Route("api/admin/loyalty")]
[ApiController]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class AdminLoyaltyController : ControllerBase
{
    private readonly ILoyaltyService _loyaltyService;
    private readonly ISystemParameterService _systemParameterService;

    public AdminLoyaltyController(
        ILoyaltyService loyaltyService,
        ISystemParameterService systemParameterService)
    {
        _loyaltyService = loyaltyService;
        _systemParameterService = systemParameterService;
    }

    [HttpPost("expire-points")]
    public async Task<ActionResult<PointExpiryResultDTO>> ExpirePoints()
    {
        return Ok(await _loyaltyService.ExpirePointsAsync(DateTime.UtcNow));
    }

    [HttpGet("point-rate")]
    public async Task<ActionResult<LoyaltyPointRateDto>> GetPointRate()
    {
        return Ok(new LoyaltyPointRateDto
        {
            VndPerPoint = await _systemParameterService.GetVndPerPointAsync()
        });
    }

    [HttpPut("point-rate")]
    public async Task<ActionResult<LoyaltyPointRateDto>> UpdatePointRate(
        [FromBody] LoyaltyPointRateUpdateDto request)
    {
        var vndPerPoint = await _systemParameterService.UpdateVndPerPointAsync(
            request.VndPerPoint);

        return Ok(new LoyaltyPointRateDto
        {
            VndPerPoint = vndPerPoint
        });
    }
}
