using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using TicketSystem.Data;
using TicketSystem.DTOs;
using TicketSystem.Helpers;
using TicketSystem.Models;
using TicketSystem.Repository.IRepository;

namespace TicketSystem.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AuthRepository(UserManager<ApplicationUser> userManager, IConfiguration configuration,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _configuration = configuration;
            _roleManager = roleManager;
        }

        public async Task<ApiResponse> GetCurrentUserAsync(string userId)
        {
            var response = new ApiResponse();
            var userIndb = await _userManager.FindByIdAsync(userId);
            if (userIndb == null)
            {
                response.IsSuccess = false;
                response.StatusCode = HttpStatusCode.NotFound.ToString();
                response.Message = "User is not Found";
                return response;
            }
            var roles = await _userManager.GetRolesAsync(userIndb);
            response.IsSuccess = true;
            response.StatusCode = HttpStatusCode.OK.ToString();

            response.Message = "User Data Successfully Fetched";
            response.Data = new
            {
                userIndb.FullName,
                userIndb.UserName,
                userIndb.Email,
                Role=roles.FirstOrDefault(),

                
            };
            return response;
        }

        public async Task<ApiResponse> LoginAsync(LoginDto loginDto)
        {
            var response = new ApiResponse();
            var userInDb = await _userManager.FindByEmailAsync(loginDto.Email);
            if (userInDb == null)
            {
                response.IsSuccess = false;
                response.StatusCode = HttpStatusCode.Unauthorized.ToString();
                response.Message = "Invalid username or password";
            }
            var checkedPassword = await _userManager.CheckPasswordAsync(userInDb, loginDto.Password);
            if (!checkedPassword)
            {
                response.StatusCode = HttpStatusCode.Unauthorized.ToString();
                response.IsSuccess = false;
                response.Message = "Invalid username or password";
                return response;
            }
            var token = GenerateJwtToken(userInDb);
            response.IsSuccess = true;
            response.StatusCode = HttpStatusCode.OK.ToString();
            response.Message = "User Login successful";
            response.Data = new
            {
                token
            };

            return response;



        }
        // JWT TOKEN
        private string GenerateJwtToken(ApplicationUser user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim("FullName",user.FullName)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<ApiResponse> RegisterAsync(RegisterDto registerDto)
        {
            var response = new ApiResponse();
            var userInDb = await _userManager.FindByEmailAsync(registerDto.Email);
            if (userInDb != null)
            {
                response.IsSuccess = false;
                response.StatusCode = HttpStatusCode.BadRequest.ToString();
                response.Message = "This email is already Exists";
            }
            var user = new ApplicationUser
            {
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                UserName = registerDto.Email
            };
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                response.IsSuccess = false;
                response.StatusCode = HttpStatusCode.BadRequest.ToString();
                response.Message = "User is not registered";
                response.Errors = result.Errors.Select(e => e.Description).ToList();
                return response;
            }

            string roleName = registerDto.RoleId switch
            {
                1 => "User",
                2 => "Agent",
                3 => "Admin",
                _ => "User"
            };

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }


            await _userManager.AddToRoleAsync(user, roleName);

            response.IsSuccess = true;
            response.StatusCode = HttpStatusCode.OK.ToString();
            response.Message = "User Successfully Registered";

            return response;


        }
        
    }
}
