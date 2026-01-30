using System.ComponentModel.DataAnnotations;

namespace BackEnd.Models
{
    public class UserModel
    {
        public Guid Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }
    }
}
