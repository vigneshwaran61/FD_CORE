using Extension;
using FD_CORE_MENU;
using FD_CORE_USER_SESSION;
using Microsoft.AspNetCore.Http;

namespace FD_CORE_BROKER_MST_BO
{
    public class AppLayoutModel
    {
        public AppLayoutModel()
        {

        }

        public FD_Menu AppMenu { get; set; }

        public SessionBO dtl { get; set; }

        public AppLayoutModel Get(HttpContext ctx)
        {

            this.dtl = ctx.Session.GetObject<SessionBO>("UserSessionDetails");

            this.AppMenu = ctx.Session.GetObject<FD_Menu>("UserMenuDetails");

            return this;
        }
    }
}
