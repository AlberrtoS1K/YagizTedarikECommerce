using CafeSalvador.Api.Dtos.Auth;
using CafeSalvador.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> userManager;

        public AuthController(UserManager<AppUser> userManager)
        {
            this.userManager = userManager;
        }

        [HttpPost("register")]

        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var email = dto.Email.Trim();
            var user = new AppUser
            {
                UserName = email,
                Email = email
            };
            var result = await userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors.Select(error => new
                {
                    error.Code,
                    error.Description
                }));
            }
            return StatusCode(201, new
            {
                message = "Kayit basariyla tamamlanmistir!"
            });
        }
    }
}

