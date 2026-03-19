using Extension;
using FD_CORE_MENU;
using FD_CORE_USER_SESSION;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;

namespace FD_CORE_AUTO_RENEWAL_PROCESS.Controllers
{
    public class DefaultController : Controller
    {
        private readonly IConfiguration _Configuration;

        public DefaultController(IConfiguration configuration)
        {
            _Configuration = configuration;
           
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet, Route("Default/SubMenuClick/{code}")]
        public IActionResult SubMenuClick(string code)
        {
            SessionBO objSessionBo = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            string ProgramID = code.Split(';')[0];
            string MenuID = code.Split(';')[1];
            objSessionBo.ProgramId = ProgramID;
            objSessionBo.MenuId = MenuID;

            DataTable dt = MenuDetails.GetFormMenuLnk(objSessionBo, _Configuration["ConnectionStrings:OracleDBString"]);
            if (dt != null && dt.Rows.Count > 0)
            {
                string AppURL = dt.Rows[0]["APP_PATH"].ToString();
                ProgramID = FD_CORE_Cipher.EnCipher(ProgramID, _Configuration["AppSettings:IPrivate_Key"], _Configuration["AppSettings:IV_Key"]);
                MenuID = FD_CORE_Cipher.EnCipher(MenuID, _Configuration["AppSettings:IPrivate_Key"], _Configuration["AppSettings:IV_Key"]);
                string UserID = FD_CORE_Cipher.EnCipher(objSessionBo.Session_ID.ToString(), _Configuration["AppSettings:IPrivate_Key"], _Configuration["AppSettings:IV_Key"]);
                string url = _Configuration["AppSettings:BaseUrl"] + AppURL + "?UserID=" + UserID + "&ProgramID=" + ProgramID + "&MenuID=" + MenuID;
                int res = UserSessionDetails.InsertSessionLog(objSessionBo, _Configuration["ConnectionStrings:OracleDBString"]);
                return Ok(new { validRespose = true, msg = url });
            }
            else
                return Ok(new { validRespose = false, msg = "" });
        }

        //void ClearSession()
        //{
        //    try
        //    {
        //        HttpContext.Session.Clear();

        //        if (TempData.Keys.Count > 0)
        //        {
        //            TempData.Clear();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }
        //}
        //public IActionResult Home()
        //{
        //    string HomeUrl = _Configuration["AppSettings:ConsoleURL"].ToString();

        //    if (!string.IsNullOrEmpty(HomeUrl))
        //    {
        //        ClearSession();
        //        SessionBO objSBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
        //        string UserID = FD_CORE_Cipher.EnCipher(objSBO.EmpCode, _Configuration["AppSettings:IPrivate_Key"], _Configuration["AppSettings:IV_Key"]);
        //        return RedirectPermanent(HomeUrl + UserID);
        //    }
        //    return View();
        //}
    }
}
