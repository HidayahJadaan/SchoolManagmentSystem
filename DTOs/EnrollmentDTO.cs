namespace SchoolManagmentSystem.DTOs
{
    public class EnrollmentDTO
    {



        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }

        public class EnrollmentDTOUpdate : EnrollmentDTO
    {
        public int Id { get; set; }
    }
    

}
