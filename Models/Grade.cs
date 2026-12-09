namespace SchoolManagmentSystem.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Students? Student { get; set; }
        public int AssignmentId { get; set; }
        public Assignment? Assignment { get; set; }
        public decimal Score { get; set; }
    }
}
