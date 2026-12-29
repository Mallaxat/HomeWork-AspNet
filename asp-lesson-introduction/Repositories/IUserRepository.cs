using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

public interface IUserRepository
{
    Task<User?> FindByUsername(string username, CancellationToken ct);
    
    Task<User> Insert(User user, CancellationToken ct);
    
    Task<bool> ExistsByUsername(string username, CancellationToken ct);
}