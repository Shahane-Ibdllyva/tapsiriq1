using FluentValidation;
using Application.Repositories;
using Domain.Models;

namespace Application.DTOs.Exam
{
    public class UpdateExamDtoValidator : AbstractValidator<UpdateExamDto>
    {
        private readonly IExamRepository _examRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IStudentRepository _studentRepository;

        public UpdateExamDtoValidator(
            IExamRepository examRepository,
            ISubjectRepository subjectRepository,
            IStudentRepository studentRepository)
        {
            _examRepository = examRepository;
            _subjectRepository = subjectRepository;
            _studentRepository = studentRepository;

            // 1. ExamId validasiyası
            RuleFor(x => x.ExamId)
                .GreaterThan(0).WithMessage("İmtahan ID-si 0-dan böyük olmalıdır.")
                .MustAsync(ExamExistsAsync)
                .WithMessage(x => $"Yenilənəcək {x.ExamId} ID-li imtahan tapılmadı!");

            // 2. ExamDate validasiyası (əgər göndərilibsə)
            RuleFor(x => x.ExamDate)
                .Must(date => !date.HasValue || date.Value > DateTime.Now.AddDays(-1))
                .When(x => x.ExamDate.HasValue)
                .WithMessage("İmtahan tarixi keçmiş ola bilməz.");

            // 3. Grade validasiyası
            RuleFor(x => x.Grade)
                .InclusiveBetween(0, 100).When(x => x.Grade.HasValue)
                .WithMessage("Qiymət 0-100 arasında olmalıdır.");

            // 4. SubjectId yoxlanışı (əgər göndərilibsə)
            When(x => x.SubjectId.HasValue && x.SubjectId.Value > 0, () =>
            {
                RuleFor(x => x.SubjectId.Value)
                    .MustAsync(SubjectExistsAsync)
                    .WithMessage(x => $"Daxil edilən Fənn (ID: {x}) tapılmadı!");
            });

            // 5. StudentId yoxlanışı (əgər göndərilibsə)
            When(x => x.StudentId.HasValue && x.StudentId.Value > 0, () =>
            {
                RuleFor(x => x.StudentId.Value)
                    .MustAsync(StudentExistsAsync)
                    .WithMessage(x => $"Daxil edilən Tələbə (ID: {x}) tapılmadı!");
            });
        }

        // ExamExistsAsync - ExistsAsync istifadə edir (daha optimal)
        private async Task<bool> ExamExistsAsync(int examId, CancellationToken cancellationToken)
        {
            return await _examRepository.ExistsAsync(examId);
        }

        private async Task<bool> SubjectExistsAsync(int subjectId, CancellationToken cancellationToken)
        {
            return await _subjectRepository.ExistsAsync(subjectId);
        }

        private async Task<bool> StudentExistsAsync(int studentId, CancellationToken cancellationToken)
        {
            return await _studentRepository.ExistsAsync(studentId);
        }
    }
}