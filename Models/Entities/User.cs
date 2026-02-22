using System.ComponentModel.DataAnnotations;

namespace CoreWeb.Models.Entities
{
    public class User
    {
        // public Guid Id { get; set; }
        [Key]
        public required int User_Id { get; set; }
        public required string User_Name { get; set; }
        public required string User_Email { get; set; }
        public required string User_Password { get; set; }
        public required string User_Username { get; set; }
        public string? User_Phone { get; set; }

    }
}
