using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Application.DTOs.Exam;
using Domain.Models;
using Application.Interfaces;
using Application.Services.Interfaces;
using FluentValidation;
using Application.Exceptions;

namespace Application.Services
{
    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateExamDto> _createValidator;
        private readonly IValidator<UpdateExamDto> _updateValidator;
        private readonly IMapper _mapper;

        public ExamService(
            IUnitOfWork unitOfWork,
            IValidator<CreateExamDto> createValidator,
            IValidator<UpdateExamDto> updateValidator,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ExamDto>> GetAllExamsAsync()
        {
            var exams = await _unitOfWork.Exams.GetExamsWithDetailsAsync();
            return _mapper.Map<IEnumerable<ExamDto>>(exams);
        }

        public async Task<ExamDto?> GetExamByIdAsync(int id)
        {
            var exam = await _unitOfWork.Exams.GetExamByIdWithDetailsAsync(id);

            if (exam == null || exam.Status == EntityStatus.Deleted)
                throw new NotFoundException($"ID-si {id} olan imtahan tapılmadı!");

            return _mapper.Map<ExamDto>(exam);
        }

        public async Task CreateExamAsync(CreateExamDto dto)
        {
            await _createValidator.ValidateAndThrowAsync(dto);

            var exists = await _unitOfWork.Exams.CheckDuplicateExamAsync(dto.StudentId, dto.SubjectId, dto.ExamDate);
            if (exists)
                throw new ConflictException("Bu tələbə üçün bu fəndən qeyd olunan tarixdə artıq imtahan mövcuddur!");

            var entity = _mapper.Map<Exam>(dto);
            entity.Grade = dto.Grade ?? 0;

            await _unitOfWork.Exams.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateExamAsync(UpdateExamDto dto)
        {
            // 1. Validasiya
            await _updateValidator.ValidateAndThrowAsync(dto);

            // 2. Mövcud imtahanı tap
            var exam = await _unitOfWork.Exams.GetByIdAsync(dto.ExamId);
            if (exam == null || exam.Status == EntityStatus.Deleted)
                throw new NotFoundException($"Yenilənəcək {dto.ExamId} ID-li imtahan tapılmadı!");

            // 3. Dublikat yoxlanışı
            var studentId = dto.StudentId ?? exam.StudentId;
            var subjectId = dto.SubjectId ?? exam.SubjectId;
            var examDate = dto.ExamDate ?? exam.ExamDate;

            var isDuplicate = await _unitOfWork.Exams.CheckDuplicateExamForUpdateAsync(
                studentId, subjectId, examDate, dto.ExamId);

            if (isDuplicate)
                throw new ConflictException("Bu tələbə üçün bu fənn və tarix üzrə artıq imtahan mövcuddur!");

            // 4. AutoMapper ilə yenilə
            _mapper.Map(dto, exam);
            exam.UpdateDate = DateTime.UtcNow;

            // 5. Transaction ilə yadda saxla
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                _unitOfWork.Exams.Update(exam);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw new Exception("Məlumat bazasında xəta baş verdi.", ex);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
        public async Task DeleteExamAsync(int id)
        {
            var exam = await _unitOfWork.Exams.GetByIdAsync(id);
            if (exam == null || exam.Status == EntityStatus.Deleted)
                throw new NotFoundException($"Silinəcək {id} ID-li imtahan tapılmadı!");

            exam.Status = EntityStatus.Deleted;

            _unitOfWork.Exams.Update(exam);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}