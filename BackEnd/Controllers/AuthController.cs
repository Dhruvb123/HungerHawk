using BackEnd.Data;
using BackEnd.Models;
using BackEnd.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;

        public AuthController(TokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login(UserModel user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string hashedPassword = HashPassword(user.Password);
            if(!VerifyPassword(user.Password, hashedPassword))
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Invalid email or password"
                });
            }

            var token = _tokenService.GenerateJwtToken(user);

            // JWT
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.Now.AddMinutes(30)
            };

            Response.Cookies.Append("jwt_token", token, cookieOptions);

            return Ok(new { message = "Login Successful"});
        }

        [HttpPost("register")]
        public IActionResult Register(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cur = UserStore.Users.FirstOrDefault(x => x.Email == model.Email);

            if (cur != null)
            {
                return Conflict(new { message = "A user with this email already exists." });
            }

            string hashedPassword = HashPassword(model.Password);

            var newUser = new UserModel
            {
                Email = model.Email,
                Password = hashedPassword
            };

            UserStore.Users.Add(newUser);

            return Ok(new { message = "Registration successful!" });
        }

        // Utility Functions
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

    }
}
