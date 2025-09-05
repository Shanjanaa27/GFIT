using Api.GFit_Web.AdminDto;
using ClassLibrary.Domain;
using ClassLibrary.Domain.Administration;
using ClassLibrary.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Api.GFit_Web.Service
{
    public class AdminService : IAdminService
    {
        private readonly GfitdevContext _dbContext;
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Constructor for AdminService
        /// </summary>
        /// <param name="dbContext"></param>
        /// <param name="config"></param>
        /// <param name="httpClient"></param>
        public AdminService(GfitdevContext dbContext, IConfiguration config, HttpClient httpClient) 
        {
            _dbContext = dbContext;
            _config = config;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Hashes the password with a unique salt using HMACSHA256
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>

        private static (string salt, byte[] hash) HashPassword(string password)
        {
            using var hmac = new HMACSHA256();
            var salt = Convert.ToBase64String(hmac.Key);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
            return (salt, hash);
        }

        /// <summary>
        /// Verifies the password against the stored hash and salt
        /// </summary>
        /// <param name="password"></param>
        /// <param name="salt"></param>
        /// <param name="storedHash"></param>
        /// <returns></returns>

        private static bool VerifyPassword(string password, string salt, byte[] storedHash)
        {
            using var hmac = new HMACSHA256(Convert.FromBase64String(salt));
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
            return storedHash.SequenceEqual(computedHash);
        }

        /// <summary>
        /// Creates a new user with hashed password and assigns role
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> CreateUserAsync(SignUpRequest request)
        {
            if (request.Password != request.ConfirmPassword)
                throw new Exception("Password and Confirm Password do not match.");  

            var existing = await _dbContext.Users
                             .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);

            if (existing != null)
                throw new Exception("PhoneNumber already registered");

            var (salt, hash) = HashPassword(request.Password);

            // gender if provided, otherwise use "Not Specified"
            Guid genderId = Guid.Empty;

            if (!string.IsNullOrEmpty(request.Gender))
            {
                genderId = await _dbContext.ReferenceItems
                    .Where(r => r.Description.ToLower() == request.Gender.ToLower()
                                && r.Reference.Name == "GenderType")
                    .Select(r => r.Id)
                    .FirstOrDefaultAsync();

                if (genderId == Guid.Empty)
                    throw new Exception($"Invalid gender: {request.Gender}");

            }
            else
            {
                genderId = await _dbContext.ReferenceItems
                    .Where(r => r.Description == "Not Specified"
                                && r.Reference.Name == "GenderType")
                    .Select(r => r.Id)
                    .FirstAsync();
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = request.UserName,
                FirstName = request.FirstName ?? "",
                LastName = request.LastName ?? "",
                Dob = request.Dob,
                Email = request.Email,
                EmailConfirmed = true,
                GenderId = genderId,
                PhoneNumber = request.PhoneNumber ?? "",
                PhoneNumberConfirmed = true,
                Salt = salt,
                Hash = hash,
                CreatedOnUtc = DateTime.UtcNow,
                ChangedOnUtc = DateTime.UtcNow,
                AccessFailedCount = 0
                
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var roleCode = request.RoleCode?.ToLower() ?? "user";

            var userClaim = new UserClaim
            {
                UserId = user.Id,
                ClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", 
                ClaimValue = roleCode.ToUpper() 
            };

            _dbContext.UserClaims.Add(userClaim);
            await _dbContext.SaveChangesAsync();

            return $"User '{request.UserName}' created with role '{roleCode}'";
        }

        /// <summary>
        /// Creates a default admin user if not exists
        /// </summary>
        /// <returns></returns>
        public async Task CreateAdminUserAsync()
        {
            var exists = await _dbContext.Users.AnyAsync(u => u.PhoneNumber == "9047027988");
            if (exists)
            {
                Console.WriteLine($"Admin with PhoneNumber already exists.");
                return; // Admin already exists
            }
            var request = new SignUpRequest
            {
                UserName = "Shanjanaa",
                Email = "shanjanaarajan98@gmail.com",
                Password = "Secure@123",
                ConfirmPassword = "Secure@123",
                PhoneNumber = "9047027988",
                RoleCode = "ADMIN",
                Gender = "Female"
            };

            var result = await CreateUserAsync(request);
            Console.WriteLine(result);
        }

        /// <summary>
        /// Authenticates user and generates JWT token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<AuthResponse> LoginAsync(LogInRequest request)
        {
            var user = await _dbContext.Users
                .Include(u => u.UserClaims)
                .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);

            if (user == null)
                throw new Exception("User not found");

            var isValid = VerifyPassword(request.Password, user.Salt, user.Hash);
            if (!isValid)
                throw new Exception("Invalid password");

            var token = GenerateJwtToken(user);
           // var token = GenerateJwtToken(user.Id, user.Email, user.UserName, "ADMIN", _config);
            Console.WriteLine("JWT Token" + token);

            
            return new AuthResponse
            {
                Message = "Login successful",
                Token = token
            };
        }



        /*  private string GenerateJwtToken(User user)
          {
              var now = DateTime.UtcNow;
              var expiry = now.AddHours(2);

              var claims = new List<Claim>
              {
                  new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                  new Claim("email", user.Email),
                  new Claim("username", user.UserName),
                  new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                  // Standard schema-based claims
                  new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                  new Claim(ClaimTypes.Email, user.Email),
                  new Claim(ClaimTypes.Name, user.FirstName),
                  new Claim(ClaimTypes.GivenName, user.UserName),
                  new Claim(ClaimTypes.Expiration, expiry.ToString("o"), ClaimValueTypes.DateTime),


              };

              var roleClaim = _dbContext.UserClaims
                      .Where(c => c.UserId == user.Id && c.ClaimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                      .Select(c => c.ClaimValue)
                      .FirstOrDefault();

              if (!string.IsNullOrEmpty(roleClaim))
              {
                 // claims.Add(new Claim(ClaimTypes.Role, roleClaim));
                  claims.Add(new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", roleClaim));
              }

              var customClaims = _dbContext.UserClaims
                       .Where(c => c.UserId == user.Id && c.ClaimType != "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                       .ToList();

              foreach (var claim in customClaims)
              {
                  claims.Add(new Claim(claim.ClaimType, claim.ClaimValue));
              }
              Console.WriteLine($"CreatedOnUtc: {user.CreatedOnUtc:o}, ChangedOnUtc: {user.ChangedOnUtc:o}");

              // Determine if this is first login and 2FA is disabled
              if (Math.Abs((user.CreatedOnUtc - user.ChangedOnUtc).TotalSeconds) < 1)
              {
                  claims.Add(new Claim(ClaimTypes.Authentication, "1"));
              }
              else
              {
                  claims.Add(new Claim(ClaimTypes.Authentication, "0"));
              }
              var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
              var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

              var token = new JwtSecurityToken(
                  issuer: _config["Jwt:Issuer"],
                  audience: _config["Jwt:Audience"],
                  claims: claims,
                  expires: DateTime.UtcNow.AddHours(2),
                  signingCredentials: creds
              );

              return new JwtSecurityTokenHandler().WriteToken(token);
          }*/

        /// <summary>
        /// Generates JWT token with user claims
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private string GenerateJwtToken(User user)
        {
            var now = DateTime.UtcNow;
            var expiry = now.AddHours(2);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Add role from UserClaims (default to "User" if null)
            var roleClaim = _dbContext.UserClaims
                .Where(c => c.UserId == user.Id && c.ClaimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                .Select(c => c.ClaimValue)
                .FirstOrDefault() ?? "User";

            claims.Add(new Claim(ClaimTypes.Role, roleClaim));

            // Determine if this is first login and 2FA is disabled
            if (Math.Abs((user.CreatedOnUtc - user.ChangedOnUtc).TotalSeconds) < 1)
            {
                claims.Add(new Claim(ClaimTypes.Authentication, "1"));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Authentication, "0"));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task SendOtpEmailAsync(string toEmail, string customerName, string otp)
        {
            var requestBody = new
            {
                from = new
                {
                    address = _config["ZeptoMail:FromAddress"],
                    name = "GHMS OTP Verification"
                },
                to = new[]
                {
                new
                {
                    email_address = new
                    {
                        address = toEmail,
                        name = customerName
                    }
                }
            },
                subject = "Your GHMS Password Reset OTP",
                htmlbody = $"<h3>Hi {customerName},</h3><p>Your OTP to reset password is: <strong>{otp}</strong>. It will expire in 5 minutes.</p>"
            };

            var requestJson = JsonSerializer.Serialize(requestBody);

            var requestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.zeptomail.in/v1.1/email")
            {
                Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
            };

            requestMessage.Headers.Add("Authorization", _config["ZeptoMail:ApiToken"]);
            requestMessage.Headers.Add("Accept", "application/json");

            var response = await _httpClient.SendAsync(requestMessage);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to send OTP email. StatusCode: {response.StatusCode}, Response: {responseContent}");
            }
        }

      /*  public async Task<string> SendOtpToEmailAsync(string email)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                throw new Exception("User not found");

            var otp = new Random().Next(100000, 999999).ToString();
            user.Udf1 = otp; // store OTP in udf1
            user.Udf2 = DateTime.UtcNow.AddMinutes(5).ToString("o"); // expiry in udf2
            await _dbContext.SaveChangesAsync();
            await SendOtpEmailAsync(user.Email, user.UserName, otp);
            // TODO: Replace with ZeptoMail or SMTP
            Console.WriteLine($"[DEBUG] OTP for {email}: {otp}");

            return "OTP sent to your email.";
        }
      */
        /*  public async Task<string> ResetPasswordWithOtpAsync(ResetPasswordWithOtp dto)
          {
              var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
              if (user == null)
                  throw new Exception("User not found");

              if (user.Udf1 != dto.OtpCode || DateTime.Parse(user.Udf2) < DateTime.UtcNow)
                  throw new Exception("Invalid or expired OTP");

              var (salt, hash) = HashPassword(dto.NewPassword);
              user.Salt = salt;
              user.Hash = hash;
              user.Udf1 = null;
              user.Udf2 = null;
              user.ChangedOnUtc = DateTime.UtcNow;

              await _dbContext.SaveChangesAsync();

              return "Password has been reset successfully.";
          }
        */

        public async Task<string> SendOtpToEmailAsync(string email)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                throw new Exception("User not found");

            // Generate 6-digit OTP
            var otp = new Random().Next(100000, 999999).ToString();

            // Save OTP and expiry (ISO 8601 UTC format)
            user.Udf1 = otp;
            user.Udf2 = DateTime.UtcNow.AddMinutes(5).ToString("o"); // e.g. 2025-09-05T07:12:00.0000000Z

            await _dbContext.SaveChangesAsync();

            // Send OTP email
            await SendOtpEmailAsync(user.Email, user.UserName, otp);

            return "OTP sent to your email.";
        }

        public async Task<string> ResetPasswordWithOtpAsync(ResetPasswordWithOtp dto)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                throw new Exception("User not found");

            if (string.IsNullOrEmpty(user.Udf1) || string.IsNullOrEmpty(user.Udf2))
                throw new Exception("OTP not generated or expired");

            // Parse expiry safely
            if (!DateTime.TryParse(user.Udf2, null, System.Globalization.DateTimeStyles.RoundtripKind, out var otpExpiry))
                throw new Exception("Invalid OTP expiry format");

            var isOtpValid = user.Udf1 == dto.OtpCode;
            var isNotExpired = otpExpiry >= DateTime.UtcNow;

            if (!isOtpValid || !isNotExpired)
                throw new Exception("Invalid or expired OTP");

            // Update password
            var (salt, hash) = HashPassword(dto.NewPassword);
            user.Salt = salt;
            user.Hash = hash;

            // Clear OTP
            user.Udf1 = null;
            user.Udf2 = null;
            user.ChangedOnUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return "Password has been reset successfully.";
        }

        /// <summary>
        /// Changes the user's password after verifying current password
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> ChangePasswordAsync(ChangePasswordRequest request)
        {
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                throw new Exception("User not found");

            // verify current password
            var isValid = VerifyPassword(request.CurrentPassword, user.Salt, user.Hash);
            if (!isValid)
                throw new Exception("Current password is incorrect");

            // hash new password
            var (newSalt, newHash) = HashPassword(request.NewPassword);

            user.Salt = newSalt;
            user.Hash = newHash;
            user.ChangedOnUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return "Password changed successfully.";
        }

        /// <summary>
        /// Checks if the current user has ADMIN role
        /// </summary>
        /// <param name="userClaims"></param>
        /// <returns></returns>
        public async Task<bool> IsCurrentUserAdminAsync(ClaimsPrincipal userClaims)
          {
              var userId = userClaims.FindFirstValue(ClaimTypes.NameIdentifier)
                           ?? userClaims.FindFirstValue(JwtRegisteredClaimNames.Sub);

              if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var guidUserId))
                  return false;

              var isAdmin = await _dbContext.UserClaims.AnyAsync(uc =>
                  uc.UserId == guidUserId &&
                  uc.ClaimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" &&
                  uc.ClaimValue == "ADMIN");

              return isAdmin;
          }

        /// <summary>
        /// Checks if the current user has MEMBER role
        /// </summary>
        /// <param name="userClaims"></param>
        /// <returns></returns>
        public async Task<bool> IsCurrentUserMemberAsync(ClaimsPrincipal userClaims)
        {
            var userId = userClaims.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? userClaims.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var guidUserId))
                return false;

            var isAdmin = await _dbContext.UserClaims.AnyAsync(uc =>
                uc.UserId == guidUserId &&
                uc.ClaimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" &&
                uc.ClaimValue == "MEMBER");

            return isAdmin;
        }

        /// <summary>
        /// Updates user profile information
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> UpdateUserProfileAsync(Guid userId, UpdateUserProfileRequest request)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            // Basic info
            if (!string.IsNullOrEmpty(request.FirstName)) user.FirstName = request.FirstName;
            if (!string.IsNullOrEmpty(request.MiddleName)) user.MiddleName = request.MiddleName;
            if (!string.IsNullOrEmpty(request.LastName)) user.LastName = request.LastName;
            if (!string.IsNullOrEmpty(request.PreferredName)) user.PrefferedName = request.PreferredName;
            if (!string.IsNullOrEmpty(request.PhoneNumber)) user.PhoneNumber = request.PhoneNumber;

            // Address
            if (!string.IsNullOrEmpty(request.Address1)) user.Address1 = request.Address1;
            if (!string.IsNullOrEmpty(request.Address2)) user.Address2 = request.Address2;
            if (!string.IsNullOrEmpty(request.City)) user.City = request.City;
            if (!string.IsNullOrEmpty(request.State)) user.State = request.State;
            if (!string.IsNullOrEmpty(request.Zip)) user.Zip = request.Zip;

            // Dob & Gender
            if (request.Dob.HasValue) user.Dob = request.Dob;
           // if (request.GenderId.HasValue) user.GenderId = request.GenderId.Value;

            user.ChangedOnUtc = DateTime.UtcNow;

            //_dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();

            return $"User '{user.UserName}' profile updated successfully.";
        }

        /// <summary>
        /// Deletes a user by userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> DeleteUserProfileAsync(Guid userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();

            return $"User '{user.UserName}' deleted successfully.";
        }

        /// <summary>
        /// Retrieves user profile by userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<UserProfileResponse> GetUserProfileAsync(Guid userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            return new UserProfileResponse
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                PreferredName = user.PrefferedName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address1 = user.Address1,
                Address2 = user.Address2,
                City = user.City,
                State = user.State,
                Zip = user.Zip,
                Dob = user.Dob,
                GenderId = user.GenderId,
                ChangedOnUtc = user.ChangedOnUtc
            };
        }

        /// <summary>
        /// Retrieves all user profiles
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserProfileResponse>> GetAllMembersAsync()
        {
            var users = await _dbContext.Users
                .Select(u => new UserProfileResponse
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    FirstName = u.FirstName,
                    MiddleName = u.MiddleName,
                    LastName = u.LastName,
                    PreferredName = u.PrefferedName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    Address1 = u.Address1,
                    Address2 = u.Address2,
                    City = u.City,
                    State = u.State,
                    Zip = u.Zip,
                    Dob = u.Dob,
                    GenderId = u.GenderId,
                    ChangedOnUtc = u.ChangedOnUtc
                })
                .ToListAsync();

            return users;
        }


    }
}
