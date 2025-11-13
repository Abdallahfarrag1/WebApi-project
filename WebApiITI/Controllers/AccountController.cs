using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiITI.DTO;
using WebApiITI.Models;

namespace WebApiITI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        //private readonly SignInManager<ApplicationUser> _signInManager;
        //private readonly TokenService _tokenService;
        private readonly IConfiguration _config;

        public AccountController(UserManager<ApplicationUser> userManager,
                                //SignInManager<ApplicationUser> signInManager,
                                //  TokenService tokenService,
                                  IConfiguration config)
        {
            _userManager = userManager;
            //_signInManager = signInManager;
            //_tokenService = tokenService;
            _config = config;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.UserName,
                FullName = dto.FullName
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, dto.Role);
            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        //public async Task<IActionResult> Login(LoginDto dto)
        //{
        //var user = await _userManager.FindByEmailAsync(dto.UserName);
        //if (user == null) return Unauthorized("Invalid userName");

        //var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        //if (!result.Succeeded) return Unauthorized("Invalid password");

        //var roles = await _userManager.GetRolesAsync(user);
        //var token = _tokenService.CreateToken(user, roles);

        //return Ok(new { token });
        //}
        public async Task<IActionResult> Login(LoginDto userDto)
        {
            if (ModelState.IsValid == true)
            {
                //check - create token
                ApplicationUser user = await _userManager.FindByNameAsync(userDto.UserName);
                if (user != null)//user name found
                {
                    bool found = await _userManager.CheckPasswordAsync(user, userDto.Password);
                    if (found)
                    {
                        //Claims Token
                        var claims = new List<Claim>();
                        claims.Add(new Claim(ClaimTypes.Name, user.UserName));
                        claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
                        claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

                        //get role
                        var roles = await _userManager.GetRolesAsync(user);
                        foreach (var itemRole in roles)
                        {
                            claims.Add(new Claim(ClaimTypes.Role, itemRole));
                        }
                        SecurityKey securityKey =
                            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));

                        SigningCredentials signincred =
                            new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
                        //Create token
                        JwtSecurityToken mytoken = new JwtSecurityToken(
                            issuer: _config["Jwt:Issuer"],
                            audience: _config["Jwt:Audience"],
                            claims: claims,
                            expires: DateTime.Now.AddHours(1),
                            signingCredentials: signincred
                            );
                        return Ok(new
                        {
                            token = new JwtSecurityTokenHandler().WriteToken(mytoken),
                            expiration = mytoken.ValidTo
                        });
                    }
                }
                return Unauthorized("Invalid UserName or password");

            }
            return Unauthorized();
        }
    }
}
