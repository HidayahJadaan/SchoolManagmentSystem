namespace SchoolManagmentSystem.Models
{
    public class Attendence
    {

        public int Id { get; set; }
        public int StudentId { get; set; }
        public Students? Student { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }

    }
}
