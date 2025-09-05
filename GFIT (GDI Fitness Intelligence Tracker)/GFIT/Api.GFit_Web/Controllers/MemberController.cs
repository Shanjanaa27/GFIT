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
    public class MemberController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public MemberController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        /// <summary>
        /// Update member profile
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [Authorize] //only logged-in users can call this
        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _adminService.UpdateUserProfileAsync(Guid.Parse(userId), request);
            return Ok(new { message = result });
        }

        /// <summary>
        /// Check if current user is a member
        /// </summary>
        /// <returns></returns>

        [Authorize]
        [HttpGet("member-only")]
        public async Task<ActionResult<bool>> IsMember()
        {
            var isAdmin = await _adminService.IsCurrentUserMemberAsync(User);
            return Ok(isAdmin);
        }

        /// <summary>
        /// Get member profile
        /// </summary>
        /// <returns></returns>

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var profile = await _adminService.GetUserProfileAsync(Guid.Parse(userId));
            return Ok(profile);
        }
    }
}
