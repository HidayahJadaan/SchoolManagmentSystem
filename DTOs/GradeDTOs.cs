namespace SchoolManagmentSystem.DTOs
{
    public class GradeDTOs
    {

        public int StudentId { get; set; }
        public int AssignmentId { get; set; }
        public decimal Score { get; set; }
    }
    public class GradeDTOUpdate : GradeDTOs
    { 
        public int Id { get; set; }
    
    }
}

