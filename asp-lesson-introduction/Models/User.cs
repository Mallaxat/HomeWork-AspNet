using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Models;

[Index(nameof(Username), IsUnique = true)]
public class User
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(32)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(64)]
    public string PasswordHash { get; set; } = string.Empty;
    
    public UserRole Role { get; set; } = UserRole.User;
}