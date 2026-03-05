using EmployeeAPI.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace EmployeeAPI.Middlewares
{
    public class JWTMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration Configuration;

        public JWTMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            Configuration = configuration;
        }

        public async Task Invoke(HttpContext context, IUserService _userService)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            await AttachUserToContext(context, token, _userService);
            context.Request.EnableBuffering();
            await _next(context);
        }

        private async Task AttachUserToContext(HttpContext context, string token, IUserService _userService)
        {
            try
            {
                if (token == null)
                {
                    context.Items["AuthCode"] = Constants.Constants.TOKEN_INVALID;
                }
                else
                {
                    var tokenPayload = CheckToken(token);
                    var user = await _userService.GetUserById(tokenPayload.ID);
                    if (user == null)
                    {
                        context.Items["AuthCode"] = Constants.Constants.TOKEN_INVALID;
                    }
                    else
                    {
                        context.Items["Payload"] = user;
                    }
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }


        public PayloadModel CheckToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var secretKey = Constants.Constants.JWT_SECRET_KEY;
                var key = Encoding.ASCII.GetBytes(secretKey);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);
                var jwtToken = (JwtSecurityToken)validatedToken;

                return new PayloadModel
                {
                    ID = Int32.Parse(jwtToken.Claims.Where(x => x.Type == "id").Select(x => x.Value).FirstOrDefault())
                };
            }
            catch (Exception ex)
            {
                ex.ToString();
                return new PayloadModel
                {
                    ID = 0,
                };
            }
        }
    }
}
