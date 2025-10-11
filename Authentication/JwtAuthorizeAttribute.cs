namespace cis_csharp.Authentication;

using cis_csharp.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class JwtAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var token = authHeader.ToString().Replace("Bearer ", "");

        var validationService = context.HttpContext.RequestServices
                                       .GetRequiredService<ITokenValidationService>();

        var isValid = await validationService.ValidateTokenAsync(token);

        if (!isValid)
        {
            context.Result = new UnauthorizedResult();
        }
    }
}