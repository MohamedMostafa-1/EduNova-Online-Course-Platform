
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TheFirstMVCApp.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; } 

        [Required]
        [RegularExpression(@"^[a-zA-Z\s]+$" , ErrorMessage = "\" Name must contain letters only \"")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        [Required]
        public string Role { get; set; } = "User";


    }
}
