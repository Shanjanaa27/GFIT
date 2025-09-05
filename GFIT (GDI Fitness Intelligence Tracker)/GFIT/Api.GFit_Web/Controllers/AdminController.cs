using Api.GFit_Web.AdminDto;
using Api.GFit_Web.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Api.GFit_Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        /// <summary>
        /// Create a new member account
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost("member-signup")]
        public async Task<IActionResult> SignUp(SignUpRequest request)
        {
            try
            {
                var result = await _adminService.CreateUserAsync(request);
                return Ok(new { Message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Login for both Admin and Member
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost("login")]
        public async Task<IActionResult> Login(LogInRequest request)
        {
            try
            {
                var result = await _adminService.LoginAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }

        }

        /// <summary>
        /// Change password for both Admin and Member
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost("change-pasword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            try
            {
                var result = await _adminService.ChangePasswordAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Check if the current user is an Admin
        /// </summary>
        /// <returns></returns>

        [Authorize]
        [HttpGet("admin-only")]
        public async Task<ActionResult<bool>> IsAdmin()
        {
            var isAdmin = await _adminService.IsCurrentUserAdminAsync(User);
            return Ok(isAdmin);
        }

        /// <summary>
        /// Delete a member profile (Admin only)
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>

        [Authorize(Roles = "ADMIN")] 
        [HttpDelete("delete-profile/{userId:guid}")]
        public async Task<ActionResult> DeleteProfile(Guid userId)
        {
            var result = await _adminService.DeleteUserProfileAsync(userId);
            return Ok(new { message = result });
        }

        /// <summary>
        /// Get a member profile (Admin only)
        /// </summary>
        /// <returns></returns>

        [Authorize(Roles = "ADMIN")]
        [HttpGet("all-members")]
        public async Task<IActionResult> GetAllMembers()
        {
            var result = await _adminService.GetAllMembersAsync();
            return Ok(result);
        }


        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromQuery] string email)
        {
             var result = await _adminService.SendOtpToEmailAsync(email);
             return Ok(new { Message = result });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordWithOtp dto)
        {
             var result = await _adminService.ResetPasswordWithOtpAsync(dto);
             return Ok(new { Message = result });
        }


    }
}
