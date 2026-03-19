using Extension;
using FD_CORE_USER_SESSION;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System.Linq;
using System.Threading.Tasks;

namespace FD_CORE_CPTP_RENEWAL_PROCESS.Helper
{
    public class AuthorizationFilter : IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext filterContext)
        {
            if (filterContext.Filters.Any(item => item is IAllowAnonymousFilter))
            {
                return;
            }

            SessionBO objSBO = filterContext.HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            if (AjaxRequestExtensions.IsAjaxRequest(filterContext.HttpContext.Request))
            {
                await Task.Run(() =>
                {
                    #region Check Session
                    if (string.IsNullOrEmpty(objSBO.EmpCode))
                    {
                        filterContext.Result = new StatusCodeResult(440);
                        return;
                    }
                    #endregion
                });
            }
            else
            {
                await Task.Run(() =>
                {
                    #region Check Session
                    if (objSBO == null)
                    {
                        filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary {
                            { "action", "Index" },
                            { "controller", "Error" },
                            { "ErrorCd", "440" }
                        });
                        return;
                    }
                    #endregion
                });
            }
        }
    }
}
