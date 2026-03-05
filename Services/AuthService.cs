using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using my_first_app.DTO;
using my_first_app.DTO.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace my_first_app.Services
{
    public class AuthService: IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AuthService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _signInManager = signInManager;
        }

        public async Task<AuthResponseDto> RegisterUserAsync(RegisterDto registerDto)
        {

            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if(existingUser != null)
            {
                return new AuthResponseDto { IsSuccess= false, Message = "User with this email already exists" };
            }

            var newUser = new IdentityUser
            {
                Email = registerDto.Email,
                UserName = registerDto.Name,
            };

            var createdUser = await _userManager.CreateAsync(newUser, registerDto.Password );

            if (!createdUser.Succeeded)
            {
                var errors = string.Join(", ", createdUser.Errors.Select(e => e.Description));
                return new AuthResponseDto { IsSuccess = false, Message = $"User creation failed: {errors}" };
            }

            if(!await _roleManager.RoleExistsAsync(registerDto.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(registerDto.Role));

            }

            await _userManager.AddToRoleAsync(newUser, registerDto.Role);

            var jwtToken = await GenerateJwtTokenAsync(newUser);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "User registered successfully",
                Token = jwtToken,
                Email = newUser.Email
            };

        }

        public async Task<string> GenerateJwtTokenAsync(IdentityUser user)
        {

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);


        }


        public async Task<AuthResponseDto> LoginUserAsync(LoginDto logindata)
        {

            var user = await _userManager.FindByEmailAsync(logindata.Email);

            if(user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "User not found!",

                };
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, logindata.Password, true);

            if (result.IsLockedOut)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "This account is locked due to too many failed attempts!"
                };
            }

            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid Credentials!",
                };
            }

            var token = await GenerateJwtTokenAsync(user);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Login successful!",
                Token = token,
            };




        }
    }
}
