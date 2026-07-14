using Application.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ExamRepository : Repository<Exam>, IExamRepository
    {
        private readonly AppDbContext _context;

        public ExamRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        // 1. Mövcudluq yoxlanışı
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Exams
                .AsNoTracking()
                .AnyAsync(e => e.ExamId == id && e.Status != EntityStatus.Deleted);
        }

        // 2. Bütün imtahanları əlaqəli məlumatlarla gətir
        public async Task<IEnumerable<Exam>> GetExamsWithDetailsAsync()
        {
            return await _context.Exams
                .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.Subject)
                .Where(e => e.Status != EntityStatus.Deleted)
                .OrderByDescending(e => e.ExamDate)
                .ToListAsync();
        }

        // 3. İmtahanı ID ilə əlaqəli məlumatlarla gətir
        public async Task<Exam?> GetExamByIdWithDetailsAsync(int id)
        {
            return await _context.Exams
                .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.Subject)
                .FirstOrDefaultAsync(e => e.ExamId == id && e.Status != EntityStatus.Deleted);
        }

        // 4. Tələbəyə görə imtahanları gətir
        public async Task<IEnumerable<Exam>> GetExamsByStudentIdAsync(int studentId)
        {
            return await _context.Exams
                .AsNoTracking()
                .Include(e => e.Subject)
                .Where(e => e.StudentId == studentId && e.Status != EntityStatus.Deleted)
                .OrderByDescending(e => e.ExamDate)
                .ToListAsync();
        }

        // 5. Fənnə görə imtahanları gətir
        public async Task<IEnumerable<Exam>> GetExamsBySubjectIdAsync(int subjectId)
        {
            return await _context.Exams
                .AsNoTracking()
                .Include(e => e.Student)
                .Where(e => e.SubjectId == subjectId && e.Status != EntityStatus.Deleted)
                .OrderByDescending(e => e.ExamDate)
                .ToListAsync();
        }

        // 6. Tarix aralığına görə imtahanları gətir
        public async Task<IEnumerable<Exam>> GetExamsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Exams
                .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.Subject)
                .Where(e => e.ExamDate >= startDate
                            && e.ExamDate <= endDate
                            && e.Status != EntityStatus.Deleted)
                .OrderBy(e => e.ExamDate)
                .ToListAsync();
        }

        // 7. Dublikat yoxlanışı (Yeni imtahan üçün)
        public async Task<bool> CheckDuplicateExamAsync(int studentId, int subjectId, DateTime examDate)
        {
            return await _context.Exams
                .AsNoTracking()
                .AnyAsync(e =>
                    e.StudentId == studentId &&
                    e.SubjectId == subjectId &&
                    e.ExamDate.Date == examDate.Date &&
                    e.Status != EntityStatus.Deleted);
        }

        // 8. Dublikat yoxlanışı (Update üçün - cari imtahanı exclude edir)
        public async Task<bool> CheckDuplicateExamForUpdateAsync(int studentId, int subjectId, DateTime examDate, int currentExamId)
        {
            return await _context.Exams
                .AsNoTracking()
                .AnyAsync(e =>
                    e.StudentId == studentId &&
                    e.SubjectId == subjectId &&
                    e.ExamDate.Date == examDate.Date &&
                    e.ExamId != currentExamId &&
                    e.Status != EntityStatus.Deleted);
        }
    }
}