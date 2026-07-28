using Application.DTOs.User;
using FluentValidation;

namespace Application.Validators
{
    public class ChangePasswordValidator
        : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.OldPassword)
                .NotEmpty()
                .WithMessage("Köhnə şifrə daxil edilməlidir.");

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .WithMessage("Yeni şifrə daxil edilməlidir.");

            RuleFor(x => x.NewPassword)
                .MinimumLength(6)
                .WithMessage("Şifrə ən azı 6 simvol olmalıdır.");

            RuleFor(x => x.ConfirmNewPassword)
                .NotEmpty()
                .WithMessage("Yeni şifrə təkrarı daxil edilməlidir.");

            RuleFor(x => x.ConfirmNewPassword)
                .Equal(x => x.NewPassword)
                .WithMessage("Yeni şifrə və təkrarı eyni deyil.");

            RuleFor(x => x.NewPassword)
                .NotEqual(x => x.OldPassword)
                .WithMessage("Yeni şifrə köhnə şifrə ilə eyni ola bilməz.");
        }
    }
}