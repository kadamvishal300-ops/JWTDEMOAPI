using JWTDEMO.Domain.Users;
using JWTDEMO.Infrastructure.Users; 
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

namespace JWTDEMO.Infrastructure.Users;

public class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public async Task AddAsync(User user)
    {
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        
        return await dbContext.Users
          .FirstOrDefaultAsync(u => u.Email == email);
    }
}
