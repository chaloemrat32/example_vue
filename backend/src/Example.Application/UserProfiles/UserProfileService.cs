using Example.Application.Interfaces.Repositories;
using Example.Application.Interfaces.Services;
using Example.Application.UserProfiles.DTOs;
using Example.Domain;
using FluentValidation;

namespace Example.Application.UserProfiles
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IValidator<CreateUserProfilesRequest> _validator;
        private readonly IUserProfileRepository _userProfileRepository;

        public UserProfileService(
            IValidator<CreateUserProfilesRequest> validator,
            IUserProfileRepository userProfileRepository)
        {
            _validator = validator;
            _userProfileRepository = userProfileRepository;
        }

        public async Task<Guid> CreateAsync(
            CreateUserProfilesRequest request,
            CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            var profile = new UserProfile
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName?.Trim(),
                LastName = request.LastName?.Trim(),
                Email = request.Email?.Trim(),
                Phone = request.Phone?.Trim(),
                ProfileImg = request.ProfileImg,
                BirthDay = request.BirthDay,
                Occupation = request.Occupation?.Trim(),
                Sex = request.Sex?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _userProfileRepository.AddAsync(profile, cancellationToken);
            return profile.Id;
        }
    }
}