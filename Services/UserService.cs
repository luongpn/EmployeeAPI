using EmployeeAPI.Dtos;
using EmployeeAPI.Dtos.Auth;
using EmployeeAPI.Models;
using EmployeeAPI.Services.Interfaces;
using EmployeeAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _dbContext;

        public UserService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User> GetUserById(int id)
        {
            return await _dbContext.Users.Where(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<JsonResultModel> Login(LoginModel model)
        {
            var existUser = await _dbContext.Users.Where(x => x.Phone == model.Phone && x.IsActive == true).FirstOrDefaultAsync();

            if (existUser == null)
            {
                return JsonResponse.Error(Constants.Constants.ERROR, "User not exist");
            }

            if (!BCrypt.Net.BCrypt.Verify(model.Password, existUser.Password))
            {
                return JsonResponse.Error(Constants.Constants.ERROR, "Invalid credentials");
            }

            var token = Util.GenerateJwtToken(existUser.Id);

            return JsonResponse.Success(new { token });
        }

        public async Task<JsonResultModel> Register(RegisterModel model)
        {
            var existUser = await _dbContext.Users.Where(x => x.Phone == model.Phone && x.IsActive == true).FirstOrDefaultAsync();

            if (existUser != null)
            {
                return JsonResponse.Error(Constants.Constants.ERROR, "User exists");
            }

            var newUser = new User
            {
                Phone = model.Phone,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password)
            };

            await _dbContext.AddAsync(newUser);
            await _dbContext.SaveChangesAsync();

            var token = Util.GenerateJwtToken(newUser.Id);

            return JsonResponse.Success(new { token });
        }
    }
}
