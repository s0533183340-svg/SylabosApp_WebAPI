using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class UserDTO
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // שדה תצוגה מחושב: שם פרטי ושם משפחה
        public string FullName { get; set; } = string.Empty;
    }
}
