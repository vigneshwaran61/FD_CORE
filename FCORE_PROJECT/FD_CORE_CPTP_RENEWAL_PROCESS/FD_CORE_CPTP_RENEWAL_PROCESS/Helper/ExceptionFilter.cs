using Extension;
using FD_CORE_EXCEPTION_UTILITY;
using FD_CORE_USER_SESSION;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FD_CORE_CPTP_RENEWAL_PROCESS.Helper
{
    public class ExceptionFilter : IAsyncExceptionFilter
    {
        private readonly IConfiguration _Configuration;
        public ExceptionFilter(IConfiguration configuration)
        {
            _Configuration = configuration;
        }
        public async Task OnExceptionAsync(ExceptionContext context)
        {
            if (!context.ExceptionHandled)
            {
                string _ConnectionString = _Configuration["ConnectionStrings:OracleDBString"];
                string _ErrorLogFilePath = _Configuration["ConnectionStrings:ErrorLogFilePath"];

                SessionBO objsession = context.HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                await ExceptionUtility.LogExceptionAsync(_ConnectionString, _ErrorLogFilePath, objsession, context, context.ActionDescriptor as ControllerActionDescriptor);

                context.ExceptionHandled = true;

                if (AjaxRequestExtensions.IsAjaxRequest(context.HttpContext.Request))
                {
                    if (context.Exception.Message.Contains("timeout"))
                    {
                        context.Result = new StatusCodeResult(408);
                    }
                    else
                    {
                        context.Result = new StatusCodeResult(500);
                    }
                }
                else
                {
                    context.Result = new RedirectToRouteResult(new RouteValueDictionary(new { controller = "Error", action = "Index" }));
                }

            }

        }
    }
}
