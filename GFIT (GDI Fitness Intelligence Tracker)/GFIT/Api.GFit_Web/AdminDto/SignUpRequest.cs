namespace Api.GFit_Web.AdminDto
{
    public class SignUpRequest
    {
        public string UserName { get; set; } = null!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; } = null!;

        public DateOnly? Dob { get; set; }
        public string Password { get; set; } = null!;

        public string ConfirmPassword { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? RoleCode { get; set; }

        public string Gender {  get; set; }
    }
}
