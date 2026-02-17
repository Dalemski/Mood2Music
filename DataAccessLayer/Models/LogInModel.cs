using System.ComponentModel.DataAnnotations;
namespace DataAccessLayer.Models
{
    public class LogInModel
    {
        [Required]
        [EmailAddress (ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }
}