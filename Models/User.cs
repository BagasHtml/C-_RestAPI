using System.ComponentModel.DataAnnotations;
using RestAPI.Types;
namespace RestAPI.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string NameUser { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(30)]
    public string EmailUser { get; set; } = string.Empty;

    [Required]
    public string PasswordUser { get; set; } = string.Empty;

    public UserRole Role { get; set; }
}