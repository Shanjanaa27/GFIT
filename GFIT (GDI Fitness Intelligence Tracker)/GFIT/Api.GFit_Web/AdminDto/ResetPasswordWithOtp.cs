namespace Api.GFit_Web.AdminDto
{
    public class ResetPasswordWithOtp
    {
        public string Email { get; set; } = null!;
        public string OtpCode { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
}
