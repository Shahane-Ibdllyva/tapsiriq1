using System.Threading.Tasks;
using Application.DTOs.LinkReset;

namespace Application.Services.Interfaces
{
    public interface ILinkResetService
    {
        Task<LinkResetResponseDto> RequestLinkResetAsync(LinkResetRequestDto dto);
        Task<LinkResetResponseDto> ConfirmLinkResetAsync(LinkResetConfirmDto dto);
    }
}