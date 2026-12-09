namespace SchoolManagmentSystem.DTOs
{
    public class AssignmentDTOs
    {
        public string Title { get; set; } = "";
        public DateTime DueDate { get; set; }
        public int CourseId { get; set; }
    }
    public class AssignmentDTOUpdate : AssignmentDTOs
    {
        public int Id { get; set; }
    }
}
