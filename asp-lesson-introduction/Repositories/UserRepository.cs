using asp_lesson_introduction.Db;
using asp_lesson_introduction.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<User?> FindByUsername(string username, CancellationToken ct)
    {
        return await context.Users.FirstOrDefaultAsync(user => user.Username == username, ct);
    }

    public async Task<User> Insert(User user, CancellationToken ct)
    {
        context.Users.Add(user);
        await context.SaveChangesAsync(ct);
        
        return user;
    }

    public async Task<bool> ExistsByUsername(string username, CancellationToken ct)
    {
        return await context.Users.AnyAsync(user => user.Username == username, ct);
    }
}