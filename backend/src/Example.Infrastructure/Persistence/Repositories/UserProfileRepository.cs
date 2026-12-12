using Example.Application.Interfaces.Repositories;
using Example.Domain;

namespace Example.Infrastructure.Persistence.Repositories
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly AppDbContext _dbContext;

        public UserProfileRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default)
        {
            await _dbContext.UserProfiles.AddAsync(profile, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}