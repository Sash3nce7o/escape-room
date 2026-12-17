using System.Security.Claims;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Core.Models.Sessions;
using EscapeRoom.Infrastructure.Services.GameSessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscapeRoom.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly IGameSessionService gameSessionService;

        public SessionsController(IGameSessionService gameSessionService)
        {
            this.gameSessionService = gameSessionService;
        }

        [HttpPost]
        public async Task<IActionResult> Start([FromBody] StartSessionRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            string? teamId = string.IsNullOrWhiteSpace(request.TeamId) ? null : request.TeamId;
            ServiceResult<SessionResponse> result = await gameSessionService.StartSessionAsync(request.GameId, userId, teamId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return CreatedAtAction(nameof(GetSession), new { id = result.Data!.Id }, result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSession(string id)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            ServiceResult<SessionResponse> result = await gameSessionService.GetSessionAsync(id, userId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpPost("{id}/hints/{hintId}")]
        public async Task<IActionResult> RevealHint(string id, string hintId)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            ServiceResult<HintResponse> result = await gameSessionService.RevealHintAsync(id, hintId, userId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpPost("{id}/answers")]
        public async Task<IActionResult> SubmitAnswer(string id, [FromBody] SubmitAnswerRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            ServiceResult<AnswerResponse> result = await gameSessionService.SubmitAnswerAsync(id, userId, request.Answer);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private IActionResult ToErrorResult(List<string> errors)
        {
            if (errors.Any(error => error.Contains("not found", StringComparison.OrdinalIgnoreCase)))
            {
                return NotFound(new { errors });
            }

            return BadRequest(new { errors });
        }
    }
}
