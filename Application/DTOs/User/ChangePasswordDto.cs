using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Köhnə şifrə daxil edilməlidir.")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Yeni şifrə daxil edilməlidir.")]
        [MinLength(6, ErrorMessage = "Şifrə ən azı 6 simvol olmalıdır.")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Yeni şifrə təkrarı daxil edilməlidir.")]
        [Compare("NewPassword", ErrorMessage = "Yeni şifrə və təkrarı eyni deyil.")]
        public string ConfirmNewPassword { get; set; }
    }
}