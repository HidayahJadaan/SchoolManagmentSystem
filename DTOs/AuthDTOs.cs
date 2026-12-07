namespace SchoolManagmentSystem.DTOs
{
    public class AuthDTOs
    {
        public class LoginDTO
        {
            public string? Username { get; set; }
            public string? Password { get; set; }
        }

//============================
        public class RegisterDTO
        {
            public string? Username { get; set; }
            public string? Password { get; set; }
            public string? Role { get; set; } = "Student";


        }
//================================
        public class RefreshTokenRequestDTO
        {
            public string? RefreshToken { get; set; } = "";
        }





    }
}
