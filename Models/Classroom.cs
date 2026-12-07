using System.ComponentModel.DataAnnotations;

namespace SchoolManagmentSystem.Models
{
    public class Classroom
    {

        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; } = "";
        public int Capacity { get; set; }





    }
}
