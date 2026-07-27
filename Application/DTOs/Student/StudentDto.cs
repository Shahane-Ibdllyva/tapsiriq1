namespace Application.DTOs.Student
{
    public class StudentDto
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; } = null!;

        public string StudentSurname { get; set; } = null!;

        public int ClassNumber { get; set; }
    }
}