namespace Example.Domain
{
    public class UserProfile
    {
        public Guid Id { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? ProfileImg { get; set; }

        public DateOnly? BirthDay { get; set; }

        public string? Occupation { get; set; }

        public string? Sex { get; set; }

        public DateTime CreatedAt { get; set; }


    }
}