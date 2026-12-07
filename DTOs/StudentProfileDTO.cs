namespace SchoolManagmentSystem.DTOs
{
    public class StudentProfileDTO
    {
        public string Address { get; set; } = "";
        public int StudentId { get; set; }
    }
    //============================
    public class StudentProfileDTOUpdate : StudentProfileDTO
    {
        public int Id { get; set; } 
    }
}
