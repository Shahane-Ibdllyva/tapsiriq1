using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.LinkReset
{
    public class LinkResetConfirmDto
    {
        [Required] 
        public string Token { get; set; }

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; }

        [Required]
        [Compare("NewPassword")]
        public string ConfirmNewPassword { get; set; }
    }
}