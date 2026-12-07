namespace SchoolManagmentSystem.DTOs
{
    public class ClassroomDTOs
    {
        public string RoomNumber { get; set; } = "";
        public int Capacity { get; set; }
    }
    public class ClassroomDTOUpdate : ClassroomDTOs
    { public int Id { get; set; } }


}
