namespace SchoolManagmentSystem.DTOs
{
    public class TeacherDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public int DepartmentId { get; set; }

    }
    public class TeacherDTOUpdate
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public int DepartmentId { get; set; }

    }
}
