using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Application.DTOs.LinkReset;
using Application.Services.Interfaces;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class LinkResetController : ControllerBase
    {
        private readonly ILinkResetService _linkResetService;

        public LinkResetController(ILinkResetService linkResetService)
        {
            _linkResetService = linkResetService;
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestLinkReset([FromBody] LinkResetRequestDto dto)
        {
            var result = await _linkResetService.RequestLinkResetAsync(dto);
            return Ok(result);
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmLinkReset([FromBody] LinkResetConfirmDto dto)
        {
            var result = await _linkResetService.ConfirmLinkResetAsync(dto);
            return Ok(result);
        }
    }
}