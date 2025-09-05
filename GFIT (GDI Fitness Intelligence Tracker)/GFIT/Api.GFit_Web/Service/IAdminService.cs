using Api.GFit_Web.AdminDto;
using System.Security.Claims;

namespace Api.GFit_Web.Service
{
    public interface IAdminService
    {
        public Task<string> CreateUserAsync(SignUpRequest request);

        public Task CreateAdminUserAsync();

        public Task<AuthResponse> LoginAsync(LogInRequest request);

        public Task<string> SendOtpToEmailAsync(string email);

        public Task<string> ResetPasswordWithOtpAsync(ResetPasswordWithOtp dto);
        public Task<string> ChangePasswordAsync(ChangePasswordRequest request);
        public Task<bool> IsCurrentUserAdminAsync(ClaimsPrincipal userClaims);

        public Task<string> UpdateUserProfileAsync(Guid userId, UpdateUserProfileRequest request);
        public Task<bool> IsCurrentUserMemberAsync(ClaimsPrincipal userClaims);
        public Task<string> DeleteUserProfileAsync(Guid userId);
        public Task<UserProfileResponse> GetUserProfileAsync(Guid userId);
        public Task<List<UserProfileResponse>> GetAllMembersAsync();
    }
}
