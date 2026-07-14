using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.LinkReset
{
    public class LinkResetRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}