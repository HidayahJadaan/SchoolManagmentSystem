namespace SchoolManagmentSystem.DTOs
{
    public class CourseDTOs
    {

        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int DepartmentId { get; set; }
        public int TeacherId { get; set; }
        public int ClassroomId { get; set; }
    }

    public class CourseDTOUpdate : CourseDTOs
    {
        public int Id { get; set; }

    }
}
