using Example.Domain;

namespace Example.Application.Interfaces.Repositories
{
    public interface IUserProfileRepository
    {
        Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default);
    }
}