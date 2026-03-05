using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Middlewares
{
    public class AuthorizeAttribute : TypeFilterAttribute
    {
        public AuthorizeAttribute() : base(typeof(AuthorizeAction))
        {

        }
    }
}
