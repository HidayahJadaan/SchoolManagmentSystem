namespace SchoolManagmentSystem.DTOs
{
    public class ExamDTOs
    {
        public string Title { get; set; } = "";
        public DateTime ExamDate { get; set; }
        public decimal TotalMarks { get; set; }
        public int CourseId { get; set; }


    }

    public class ExamDTOUpdate : ExamDTOs
    {
        public int Id { get; set; }
    }
}
