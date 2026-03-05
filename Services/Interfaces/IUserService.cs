using EmployeeAPI.Dtos;
using EmployeeAPI.Dtos.Auth;
using EmployeeAPI.Models;

namespace EmployeeAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> GetUserById(int id);
        Task<JsonResultModel> Register(RegisterModel model);
        Task<JsonResultModel> Login(LoginModel model);
    }
}
