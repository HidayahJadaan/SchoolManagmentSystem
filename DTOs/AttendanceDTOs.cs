namespace SchoolManagmentSystem.DTOs
{
    public class AttendanceDTOs
    {

       
            public int StudentId { get; set; }
            public int CourseId { get; set; }
            public DateTime Date { get; set; }
            public bool IsPresent { get; set; }
        }
        public class AttendanceDTOUpdate : AttendanceDTOs 
        { 
            public int Id { get; set; }
        }
    
}
