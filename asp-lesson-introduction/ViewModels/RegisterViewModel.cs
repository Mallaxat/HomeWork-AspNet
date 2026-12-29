using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.ViewModels;

public class RegisterViewModel
{
    [Display(Name = "Логин")]
    [Required(ErrorMessage = "Введите логин")]
    [MaxLength(length: 32, ErrorMessage = "Логин не должен превышать 32 символа")]
    public string Username { get; set; } = string.Empty;
    
    [Display(Name = "Пароль")]
    [Required(ErrorMessage = "Введите пароль")]
    [MaxLength(length: 64, ErrorMessage = "Пароль не должен превышать 64 символа")]
    public string Password { get; set; } = string.Empty;
    
    [Display(Name = "Подтверждение пароля")]
    [Required(ErrorMessage = "Введите подтверждение пароля")]
    [MaxLength(length: 64, ErrorMessage = "Пароль не должен превышать 64 символа")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }
}