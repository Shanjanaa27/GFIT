namespace Api.GFit_Web.AdminDto
{
    public class UserProfileResponse
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = null!;
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? PreferredName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Zip { get; set; }
        public DateOnly? Dob { get; set; }
        public Guid GenderId { get; set; }
        public DateTime ChangedOnUtc { get; set; }
    }
}
