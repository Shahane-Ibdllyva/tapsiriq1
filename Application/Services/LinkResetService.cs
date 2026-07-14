using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.LinkReset;
using Application.Exceptions;
using Application.Interfaces;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class LinkResetService : ILinkResetService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly ILogger<LinkResetService> _logger;

        public LinkResetService(
            IUnitOfWork unitOfWork,
            IEmailService emailService,
            IEmailTemplateService emailTemplateService,
            ILogger<LinkResetService> logger)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _emailTemplateService = emailTemplateService;
            _logger = logger;
        }

        /// 1. Addım: İstifadəçiyə link göndər
        public async Task<LinkResetResponseDto> RequestLinkResetAsync(LinkResetRequestDto dto)
        {
            // 1. İstifadəçini email ilə tap
            var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
            if (user == null || user.Status == EntityStatus.Deleted)
                throw new NotFoundException("Bu e-poçt ünvanı ilə qeydiyyatdan keçmiş istifadəçi tapılmadı!");

            // 2. Aktiv link varmı yoxla (Task 2 - UTP-də olduğu kimi)
            var activeToken = await _unitOfWork.LinkResetTokens.GetLastValidTokenByUserIdAsync(user.UserId);
            if (activeToken != null)
            {
                var remainingTime = activeToken.ExpiryDate - DateTime.UtcNow;
                throw new BadRequestException(
                    $"Siz artıq aktiv sıfırlama linkinə sahibsiniz. Zəhmət olmasa {remainingTime.Minutes} dəqiqə {remainingTime.Seconds} saniyə gözləyin."
                );
            }

            // 3. Köhnə token-ləri ləğv et
            var existingToken = await _unitOfWork.LinkResetTokens.GetLastValidTokenByUserIdAsync(user.UserId);
            if (existingToken != null)
            {
                existingToken.IsRevoked = true;
                existingToken.UpdateDate = DateTime.UtcNow;
                _unitOfWork.LinkResetTokens.Update(existingToken);
                await _unitOfWork.SaveChangesAsync();
            }

            // 4. Unikal link tokeni yarat (GUID)
            var token = GenerateLinkToken();

            // 5. Token obyekti yarat (5 dəqiqə bitmə müddəti)
            var resetToken = new LinkResetToken
            {
                UserId = user.UserId,
                Token = token,
                CreatedAt = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                IsRevoked = false,
                InsertDate = DateTime.UtcNow,
                InsertByUserId = user.UserId,
                Status = EntityStatus.Active
            };

            // 6. Token-i bazaya yaz
            await _unitOfWork.LinkResetTokens.AddAsync(resetToken);
            await _unitOfWork.SaveChangesAsync();

            // 7. Email göndər (Link ilə)
            try
            {
                var fullName = $"{user.FirstName} {user.LastName}";
                var resetLink = $"https://localhost:5104/reset-password-link?token={token}";
                var body = _emailTemplateService.GetLinkResetEmail(fullName, resetLink);

                await _emailService.SendEmailAsync(
                    user.Email,
                    "🔐 Şifrə Sıfırlama Linki",
                    body,
                    isHtml: true
                );

                _logger.LogInformation($"✅ Şifrə sıfırlama linki {user.Email} ünvanına göndərildi. Token: {token}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Şifrə sıfırlama linki göndərilmədi: {user.Email}");
            }

            return new LinkResetResponseDto
            {
                IsSuccess = true,
                Message = "Şifrə sıfırlama linki email ünvanınıza göndərildi. Link 5 dəqiqə ərzində etibarlıdır.",
                ExpiryDate = resetToken.ExpiryDate
            };
        }

        /// 2. Addım: Link-i təsdiqlə və şifrəni yenilə
        public async Task<LinkResetResponseDto> ConfirmLinkResetAsync(LinkResetConfirmDto dto)
        {
            // 1. Token-i bazada tap
            var resetToken = await _unitOfWork.LinkResetTokens.GetByTokenAsync(dto.Token);
            if (resetToken == null)
                throw new BadRequestException("Yanlış və ya istifadə olunmuş link!");

            // 2. Vaxt yoxlaması (5 dəqiqə)
            if (resetToken.ExpiryDate < DateTime.UtcNow)
                throw new BadRequestException("Link-in etibarlılıq müddəti bitmişdir. Yenidən link istəyin!");

            // 3. Link artıq istifadə olunub?
            if (resetToken.IsUsed)
                throw new BadRequestException("Bu link artıq istifadə olunmuşdur!");

            // 4. Link ləğv edilib?
            if (resetToken.IsRevoked)
                throw new BadRequestException("Bu link ləğv edilmişdir. Yenidən link istəyin!");

            // 5. İstifadəçini tap
            var user = await _unitOfWork.Users.GetByIdAsync(resetToken.UserId);
            if (user == null || user.Status == EntityStatus.Deleted)
                throw new NotFoundException("İstifadəçi tapılmadı!");

            // 6. Yeni şifrəni hash-lə
            user.PasswordHash = ComputeMD5Hash(dto.NewPassword);
            user.UpdateDate = DateTime.UtcNow;

            // 7. Token-i istifadə olunmuş kimi işarələ
            resetToken.IsUsed = true;
            resetToken.UpdateDate = DateTime.UtcNow;

            // 8. Transaction ilə dəyişiklikləri yadda saxla
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                _unitOfWork.Users.Update(user);
                _unitOfWork.LinkResetTokens.Update(resetToken);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation($"✅ {user.Email} üçün şifrə link ilə sıfırlandı. Token: {dto.Token}");
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            return new LinkResetResponseDto
            {
                IsSuccess = true,
                Message = "Şifrə uğurla sıfırlandı. Yeni şifrə ilə daxil ola bilərsiniz."
            };
        }

      
        private string GenerateLinkToken()
        {
            return Guid.NewGuid().ToString("N"); // 32 simvol (heç bir tire yoxdur)
        }

        private string ComputeMD5Hash(string password)
        {
            using var md5 = MD5.Create();
            byte[] inputBytes = Encoding.UTF8.GetBytes(password);
            byte[] hashBytes = md5.ComputeHash(inputBytes);
            return Convert.ToHexString(hashBytes).ToLower();
        }
    }
}