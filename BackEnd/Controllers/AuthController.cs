using BackEnd.Data;
using BackEnd.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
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

            return Ok();
        }

        [HttpPost("register")]
        public IActionResult Register(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cur = User.Users.FirstOrDefault(x => x.Email == model.Email);

            string hashedPassword = HashPassword(model.Password);

            
            

            return Ok();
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
