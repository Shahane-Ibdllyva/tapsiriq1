using System;

namespace Application.DTOs.Exam
{
    public class ExamDto
    {
        public int ExamId { get; set; }
        public int SubjectId { get; set; }
        public int StudentId { get; set; }
        public DateTime ExamDate { get; set; }
        public int? Grade { get; set; }
        public string StudentFullName { get; set; }

        public string SubjectName { get; set; }
    }
}