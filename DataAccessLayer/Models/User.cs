using System.ComponentModel.DataAnnotations;
namespace DataAccessLayer.Models
{
public class User
{
    [Key]
    public int AccountId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
    public bool IsActive { get; set; } = true;
    public string ProfilePictureUrl { get; set; }

}
}