using EmployeeAPI.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.VisualBasic;

namespace EmployeeAPI.Middlewares
{
    public class AuthorizeAction : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authCode = (int?)context.HttpContext.Items["AuthCode"];
            if (authCode == Constants.Constants.TOKEN_INVALID)
            {
                context.Result = new JsonResult(JsonResponse.Error(Constants.Constants.TOKEN_INVALID, Constants.Constants.MESSAGE_TOKEN_INVALID))
                { };
            }
            else if (authCode == Constants.Constants.TOKEN_ERROR)
            {
                context.Result = new JsonResult(JsonResponse.Error(Constants.Constants.TOKEN_ERROR, Constants.Constants.MESSAGE_TOKEN_ERROR))
                { };
            }
        }
    }
}
