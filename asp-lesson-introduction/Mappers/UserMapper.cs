using asp_lesson_introduction.Dtos.User;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Security;

namespace asp_lesson_introduction.Mappers;

public static class UserMapper
{
    public static UserDto ToDto(this User user) => new UserDto(user.Id, user.Username, Enum.GetName(user.Role)!);

    public static User ToModel(this UserRegisterDto dto, IPasswordHasher passwordHasher) => new()
    {
        Username = dto.Username,
        PasswordHash = passwordHasher.HashPassword(dto.Password)
    };
}