using System.ComponentModel.DataAnnotations;

namespace CookieHomeWork.Dto;

public class LoginDto
{
    [Required(ErrorMessage = "Укажите email.")]
    [EmailAddress(ErrorMessage = "Введите корректный email.")]
    public string Email { get; set; } = string.Empty;
}
