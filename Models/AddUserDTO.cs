namespace CoreWeb.Models
{
    public class AddUserDTO
    {
        public required string User_Name { get; set; }
        public required string User_Email { get; set; }
        public required string User_Password { get; set; }
        public required string User_Username { get; set; }
        public string? User_Phone { get; set; }
    }
}
