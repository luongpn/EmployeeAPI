using EmployeeAPI.Dtos;
using EmployeeAPI.Dtos.Auth;
using EmployeeAPI.Middlewares;
using EmployeeAPI.Models;
using EmployeeAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace EmployeeAPI.Controllers.App.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("Details")]
        [Authorize]
        public async Task<JsonResultModel> GetDetails()
        {
            var user = (User)HttpContext.Items["Payload"];
            var details = await _userService.GetUserById(user.Id);
            return JsonResponse.Success(details);
        }

        [HttpPost("Register")]
        public async Task<JsonResultModel> Register(RegisterModel model)
        {
            return await _userService.Register(model);
        }

        [HttpPost("Login")]
        public async Task<JsonResultModel> Login(LoginModel model)
        {
            return await _userService.Login(model);
        }


    }
}
