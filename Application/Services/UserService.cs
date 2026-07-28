using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using FluentValidation;
using Application.DTOs.User;
using Application.Exceptions;
using Domain.Models;
using Application.Services.Interfaces;
using Application.Interfaces;
using tapsiriq1.Domain.Entities;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;      
        private readonly IMapper _mapper;
        private readonly IValidator<CreateUserDto> _createValidator;
        //private readonly IValidator<UpdateUserDto> _updateValidator;
        private readonly IAppFileService _fileService;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IValidator<ChangePasswordDto> _changePasswordValidator;

        public UserService(
            IUnitOfWork unitOfWork,                   
            IMapper mapper,
            IValidator<CreateUserDto> createValidator,
              //IValidator<UpdateUserDto> updateValidator,
              IValidator<ChangePasswordDto> changePasswordValidator,
            IAppFileService fileService,
            IEmailService emailService,                    
    IEmailTemplateService emailTemplateService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            //_updateValidator = updateValidator;
            _changePasswordValidator = changePasswordValidator;
            _fileService = fileService;
            _emailService = emailService;
            _emailTemplateService = emailTemplateService;
        }

        public async Task<IEnumerable<UserListDto>> GetAllUsersAsync()
        {
            return await _unitOfWork.Users.GetAllActiveUsersDtoAsync();
        }

        public IQueryable<UserListDto> GetUsersQueryable()
        {
            return _unitOfWork.Users.GetUsersQueryable();
        }

        public async Task<UpdateUserDto?> GetUserByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetUserWithFileAsync(id);
            if (user == null || user.Status == EntityStatus.Deleted)
                throw new NotFoundException($"ID-si {id} olan istifadəçi sistemdə tapılmadı!");
            return _mapper.Map<UpdateUserDto>(user);
        }

        public async Task CreateUserAsync(CreateUserDto dto, int currentUserId)
        {
            await _createValidator.ValidateAndThrowAsync(dto);

            // Department mövcudluğu
            var departmentExists = await _unitOfWork.Departments.CheckDepartmentExistsAsync(dto.DepartmentId);
            if (!departmentExists)
                throw new NotFoundException($"Daxil edilən Şöbə (ID: {dto.DepartmentId}) sistemdə tapılmadı!");

            var emailExists = await _unitOfWork.Users.CheckEmailExistsAsync(dto.Email);
            if (emailExists)
                throw new ConflictException("Bu e-poçt ünvanı ilə qeydiyyatdan keçmiş istifadəçi artıq mövcuddur!");

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = ComputeMD5Hash(dto.Password);
            user.Status = EntityStatus.Active;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                await _unitOfWork.Users.AddAsync(user);

                if (dto.ProfilePicture != null)
                {
                    user.AppFile = await _fileService.ProcessAndCreateAsync(dto.ProfilePicture, currentUserId);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                //  TRANSACTION UĞURLU BAŞA ÇATDI. İNDİ MAİL GÖNDƏRİK.
                // (Test üçün await ilə göndəririk - API 5-10 saniyə gecikəcək)
                try
                {
                    var fullName = $"{user.FirstName} {user.LastName}";
                    var body = _emailTemplateService.GetWelcomeEmail(fullName, user.Username);
                    await _emailService.SendEmailAsync(user.Email, "Xoş gəldiniz!", body, isHtml: true);
                }
                catch (Exception mailEx)
                {
                    // Mail göndərilməsə belə, istifadəçi yaradıldı. Sadəcə log yazaq.
                    // Hələ ILogger inject etməmişiksə, Console-a yazaq.
                    Console.WriteLine($"❌ Mail göndərilmədi: {mailEx.Message}");
                    // İstəsəniz, burada xətanı yenidən ata bilərsiniz (throw), amma test üçün atmayaq.
                }
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task UpdateUserAsync(UpdateUserDto dto, int currentUserId)
        {
            var user = await _unitOfWork.Users.GetUserWithFileAsync(dto.UserId);

            if (user == null || user.Status == EntityStatus.Deleted)
                throw new NotFoundException($"ID-si {dto.UserId} olan istifadəçi sistemdə tapılmadı!");

            var departmentExists = await _unitOfWork.Departments
                .CheckDepartmentExistsAsync(dto.DepartmentId);

            if (!departmentExists)
                throw new NotFoundException($"Daxil edilən Şöbə (ID: {dto.DepartmentId}) tapılmadı!");

            var emailExists = await _unitOfWork.Users
                .CheckEmailExistsForUpdateAsync(dto.Email, dto.UserId);

            if (emailExists)
                throw new ConflictException("Bu e-poçt ünvanı başqa bir istifadəçi tərəfindən istifadə edilir!");

            // Köhnə faylı yadda saxla
            var oldImageId = user.ImageId;
            var oldAppFile = user.AppFile;

            // Digər sahələri yenilə
            _mapper.Map(dto, user);

            // Mapper fayl əlaqəsini pozmasın
            user.ImageId = oldImageId;
            user.AppFile = oldAppFile;

            user.UpdateDate = DateTime.UtcNow;
            user.UpdateByUserId = currentUserId;

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // İstifadəçi mövcud faylı silmək istəyibsə
                if (dto.RemoveCurrentFile && user.ImageId.HasValue)
                {
                    await _fileService.HardDeleteFileAsync(user.ImageId.Value);

                    user.ImageId = null;
                    user.AppFile = null;

                    oldImageId = null;
                    oldAppFile = null;
                }

                // Yeni fayl seçilibsə
                if (dto.ProfilePicture != null)
                {
                    // Əgər hələ köhnə fayl qalırsa onu sil
                    if (oldImageId.HasValue)
                    {
                        await _fileService.HardDeleteFileAsync(oldImageId.Value);

                        user.ImageId = null;
                        user.AppFile = null;
                    }

                    // Yeni faylı yarat
                    var newFile = await _fileService.ProcessAndCreateAsync(
                        dto.ProfilePicture,
                        currentUserId);

                    user.AppFile = newFile;
                    user.ImageId = newFile.Id;
                }

                _unitOfWork.Users.Update(user);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null || user.Status == EntityStatus.Deleted)
                throw new NotFoundException($"Silinəcək {id} ID-li istifadəçi tapılmadı!");

            user.Status = EntityStatus.Deleted;
            user.UpdateDate = DateTime.UtcNow;

            if (user.ImageId.HasValue)
            {
                await _fileService.DeleteFileAsync(user.ImageId.Value, 0);
            }

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            await _changePasswordValidator.ValidateAndThrowAsync(dto);

            // İstifadəçini bloklama məlumatları ilə birlikdə gətir
            var user = await _unitOfWork.Users.GetUserWithLockoutInfoAsync(userId);

            if (user == null || user.Status == EntityStatus.Deleted)
                throw new NotFoundException("İstifadəçi tapılmadı!");

            // İstifadəçi bloklanıbsa
            if (await _unitOfWork.Users.IsUserLockedOutAsync(userId))
            {
                throw new BadRequestException(
                    "Çox sayda səhv cəhd.",
                    user.LockoutEndDate
                );
            }

            // Köhnə şifrəni yoxla
            var oldPasswordHash = ComputeMD5Hash(dto.OldPassword);

            if (user.PasswordHash != oldPasswordHash)
            {
                // Cəhd sayını artır
                await _unitOfWork.Users.IncrementFailedAttemptCountAsync(userId);

                // Dəyişiklikləri DB-yə yaz
                await _unitOfWork.SaveChangesAsync();

                // Yenilənmiş istifadəçini yenidən oxu
                var updatedUser = await _unitOfWork.Users.GetUserWithLockoutInfoAsync(userId);

                if (updatedUser == null)
                    throw new NotFoundException("İstifadəçi tapılmadı!");

                // 3-cü səhv cəhddirsə
                if (updatedUser!.FailedPasswordAttemptCount >= 3)
                {
                    var lockDuration = TimeSpan.FromMinutes(15);

                    await _unitOfWork.Users.LockUserAsync(
                        userId,
                        lockDuration);

                    await _unitOfWork.SaveChangesAsync();


                    var lockoutEndDate =
                        DateTime.UtcNow.Add(lockDuration);


                    throw new LockoutException(
                        "Çox sayda səhv cəhd.",
                        updatedUser.FailedPasswordAttemptCount,
                        lockoutEndDate
                    );
                }
                var remainingAttempts = 3 - updatedUser.FailedPasswordAttemptCount;

                throw new BadRequestException(
                    $"Köhnə şifrə yanlışdır. {remainingAttempts} cəhd qaldı."
                );
            }

            // Köhnə şifrə düzgündür -> sayğacı sıfırla
            await _unitOfWork.Users.ResetFailedAttemptCountAsync(userId);

            // Yeni şifrəni hash-lə
            var newPasswordHash = ComputeMD5Hash(dto.NewPassword);

            // Şifrəni dəyiş
            await _unitOfWork.Users.ChangePasswordAsync(
                userId,
                newPasswordHash);

            // Bütün dəyişiklikləri DB-yə yaz
            await _unitOfWork.SaveChangesAsync();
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