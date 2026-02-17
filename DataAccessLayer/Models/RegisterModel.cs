using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Models
{
public class RegisterModel
{
    [Key]
    public int AccountId { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [RegularExpression(@"^[a-zA-Z''-'\s]{1,40}$", ErrorMessage = "Special characters are not allowed.")]
    [StringLength(50), MinLength(3)]
    public string Name { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password), MinLength(8), MaxLength(20)]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*[^\da-zA-Z]).{8,20}$", ErrorMessage = "Password must be between 8 and 20 characters, and contain at least one uppercase letter and one special character.")]
    public string Password { get; set; }

    [Required]
    [DataType(DataType.Password), MinLength(8), MaxLength(20)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
}
}
