using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using ThePlatformCore.Services;

namespace ThePlatformCore.Middleware;

internal sealed class EntityProfileMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var action = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();
        if (context.User.Identity?.IsAuthenticated == true &&
            HttpMethods.IsGet(context.Request.Method) && action != null &&
            endpoint!.Metadata.GetMetadata<IAuthorizeData>() != null &&
            endpoint.Metadata.GetMetadata<IAllowAnonymous>() == null && RequiresProfile(action) &&
            (!EntityProfileSession.HasWorkspace(context.Session) ||
             !EntityProfileSession.HasSelection(context.Session, context.User.Identity.Name) ||
             context.Session.GetString(EntityProfileSession.ProfileCompleted) == "0"))
        {
            var destination = context.Request.PathBase + context.Request.Path + context.Request.QueryString;
            var checkpoint = context.Request.PathBase.Add(new PathString("/Account/ContinueSignIn"));
            context.Response.Redirect(checkpoint + QueryString.Create("returnUrl", destination));
            return;
        }

        await next(context);
    }

    private static bool RequiresProfile(ControllerActionDescriptor action) =>
        action.ControllerName is not ("License" or "Error") &&
        !(action.ControllerName == "Home" && action.ActionName == "Error") &&
        !(action.ControllerName == "Account" && action.ActionName is "ContinueSignIn" or "SelectProfile" or "SetProfile" or "Onboarding");
}
