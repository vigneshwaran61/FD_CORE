using Extension;
using FD_CORE_EXCEPTION_UTILITY;
using FD_CORE_USER_SESSION;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FD_CORE_BATCH_REPAYMENT_PROCESS.Controllers
{
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        private readonly IConfiguration _Configuration;
        public IActionResult Index(string ErrorCd)
        {
            if (!string.IsNullOrEmpty(ErrorCd))
            {
                ErrorCd = "999";
            }
            switch (ErrorCd)
            {
                case "400":
                    ViewBag.Message = "Bad Request";
                    break;
                case "401":
                    ViewBag.Message = "Unauthorized";
                    break;
                case "403":
                    ViewBag.Message = "Forbidden";
                    break;
                case "404":
                    ViewBag.Message = "Not Found";
                    break;
                case "408":
                    ViewBag.Message = "Request Timeout";
                    break;
                case "440":
                    ViewBag.Message = "Session Timeout";
                    break;
                case "500":
                    ViewBag.Message = "Internal Server Error";
                    break;
                case "502":
                    ViewBag.Message = "Bad Gateway";
                    break;
                case "503":
                    ViewBag.Message = "Service Unavailable";
                    break;
                default:
                    ViewBag.Message = "Something went wrong..";
                    break;
            }
            return View();
        }
        public ErrorController(IConfiguration configuration)
        {
            _Configuration = configuration;
        }
        public IActionResult Home()
        {
            string LoginURL = _Configuration["AppSettings:LoginURL"].ToString();
            //if (objSessionBo == null)
            //    return Redirect(LogOutUrl);
            //else
            if (!string.IsNullOrEmpty(LoginURL))
            {
                ClearSession();
                return Redirect(LoginURL);
            }
            return View();
        }
        void ClearSession()
        {
            try
            {
                HttpContext.Session.Clear();

                if (TempData.Keys.Count > 0)
                {
                    TempData.Clear();
                }
            }
            catch (Exception)
            {
            }
        }
        [HttpPost]
        public async Task<IActionResult> ExceptionLog(string ErrorMsg)
        {
            SessionBO session = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            await ExceptionUtility.ClientSideErrorLog(ErrorMsg, _Configuration["AppSettings:ErrorLogFilePath"], session);
            return Ok();
        }

    }
}
