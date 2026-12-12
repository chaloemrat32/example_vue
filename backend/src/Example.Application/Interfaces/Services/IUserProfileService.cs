using Example.Application.UserProfiles.DTOs;

namespace Example.Application.Interfaces.Services
{
    public interface IUserProfileService
    {
        Task<Guid> CreateAsync(CreateUserProfilesRequest request, CancellationToken cancellationToken = default);
    }
}