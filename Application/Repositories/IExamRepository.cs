using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Repositories
{
    public interface IExamRepository : IRepository<Exam>
    {
        // Əsas metodlar
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Exam>> GetExamsWithDetailsAsync();
        Task<Exam?> GetExamByIdWithDetailsAsync(int id);

        // Filter metodları
        Task<IEnumerable<Exam>> GetExamsByStudentIdAsync(int studentId);
        Task<IEnumerable<Exam>> GetExamsBySubjectIdAsync(int subjectId);
        Task<IEnumerable<Exam>> GetExamsByDateRangeAsync(DateTime startDate, DateTime endDate);

        // Dublikat yoxlanışı
        Task<bool> CheckDuplicateExamAsync(int studentId, int subjectId, DateTime examDate);
        Task<bool> CheckDuplicateExamForUpdateAsync(int studentId, int subjectId, DateTime examDate, int excludeId);
    }
}