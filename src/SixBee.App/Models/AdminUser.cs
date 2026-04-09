using System.ComponentModel.DataAnnotations;

namespace SixBee.App.Models;

public class AdminUser
{
    public int Id { get; set; }

    [Required]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string PasswordHash { get; set; } = string.Empty;
}
