using Microsoft.AspNetCore.Authorization;
using StudentApi.Authorization;
using System.Security.Claims;
public class UserOwnerOrAdminHandler : AuthorizationHandler<UserOwnerOrAdminRequirement, int>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,UserOwnerOrAdminRequirement requirement,int UserId)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }
        
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);


        if (int.TryParse(userId, out int authenticatedUserId) && authenticatedUserId == UserId)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
