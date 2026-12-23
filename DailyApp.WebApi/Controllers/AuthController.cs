using DailyApp.WebApi.DataModel;
using DailyApp.WebApi.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.X86;

namespace DailyApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MyDbContext ctx;
        private readonly ILogger<AuthController> _logger;

        public AuthController(MyDbContext ctx, ILogger<AuthController> logger)
        {
            this.ctx = ctx;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<RegisterResponse>>> Register([FromBody] RegisterRequest request)
        {
            string UserName = request.UserName;
            string UserEmail = request.UserEmail;
            string UserPassword = request.UserPassword;

            var user1 = await ctx.Users.AnyAsync(u => u.UserEmail == UserEmail);
            if (user1)
            {
                return Ok(ApiResponse<RegisterResponse>.Fail("账号已存在!"));
            }
            else
            {
                var user2 = new User { UserName = UserName, UserEmail = UserEmail, UserPassword = UserPassword, RegisterTime = DateTime.UtcNow };
                 ctx.Users.Add(user2);
                await ctx.SaveChangesAsync();
                _logger.LogInformation($"用户{UserName}注册成功!");

                var response = new RegisterResponse
                {
                    Result = "登录成功",
                    UserId = user2.UserId,
                    UserName = user2.UserName
                };


                return Ok(ApiResponse<RegisterResponse>.Success(response,"注册成功!欢迎您的访问"));
            }

        }


        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> TLogin([FromBody] LoginRequest request)
        {
            string UserEmail = request.UserEmail;
            string UserPassword = request.UserPassword;

            var user3 = await ctx.Users.FirstOrDefaultAsync(u => u.UserEmail == UserEmail);
            if (user3 == null || user3.IsDeleted)
            {
                return Ok(ApiResponse<LoginResponse>.Fail("账号或密码错误!"));
            }

            if (user3.UserPassword != UserPassword)
            {
                return Ok(ApiResponse<LoginResponse>.Fail("账号或密码错误!"));
            }
            else
            {
                var response = new LoginResponse
                {
                    Result = "登录成功",
                    UserId = user3.UserId,
                    UserEmail=user3.UserEmail,
                    UserName=user3.UserName
                };

                return Ok(ApiResponse<LoginResponse>.Success(response,"登录成功"));
            }
        }


        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok("ok");
        }


    }
}
