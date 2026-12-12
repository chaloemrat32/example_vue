
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Example.Application.UserProfiles.DTOs
{
    public class CreateUserProfilesRequest
    {
        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("phone")]
        public string? Phone { get; set; }

        [JsonPropertyName("profileImg")]
        public string? ProfileImg { get; set; }

        [JsonPropertyName("birthDay")]
        public DateOnly? BirthDay { get; set; }

        [JsonPropertyName("occupation")]
        public string? Occupation { get; set; }

        [JsonPropertyName("sex")]
        public string? Sex { get; set; }
    }
}