using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Extension;
using Newtonsoft.Json;
using FD_CORE_MENU;
using FD_CORE_EXCEPTION_UTILITY;

using Microsoft.Extensions.Configuration;

using System;
using FD_CORE_USER_SESSION;

namespace FD_CORE_AUTO_RENEWAL_PROCESS.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        SessionBO objsession = null;
        //private readonly IConsole _IConsole;

        private readonly IConfiguration Configuration;

        public HomeController(IConfiguration configuration)
        {
            Configuration = configuration;
            // _IConsole = IConsole;
        }

        public IActionResult Index(string UserID, string ProgramID, string MenuID)
        {
            try
            {
                //UserID = "23074046";
                //MenuID = "39nBw1ujcicc0iGdSvXjzg==";
                //ProgramID = "6V6uBbciA1dEbXYrzaeulxsjxVut0DEnoCLT4vfoKH4=";

                if (Configuration["AppSettings:Envoirnment"] == "Development")
                {
                    //UserID = "dmyNlc2+u7G8/aYoAjFKRg==";
                    //UserID = "pw6kvbIat6CPxSLCpf9U+xjMH0AAqXtc80JPAjmN8f8="; 19755
                    UserID = FD_CORE_Cipher.EnCipher("114046", Configuration["AppSettings:IPrivate_Key"], Configuration["AppSettings:IV_Key"]);
                    ProgramID = FD_CORE_Cipher.EnCipher("FDME0180", Configuration["AppSettings:IPrivate_Key"], Configuration["AppSettings:IV_Key"]);
                    MenuID = FD_CORE_Cipher.EnCipher("FDMG010", Configuration["AppSettings:IPrivate_Key"], Configuration["AppSettings:IV_Key"]);
                }
                else if (string.IsNullOrEmpty(UserID) && string.IsNullOrEmpty(ProgramID) && string.IsNullOrEmpty(MenuID))
                {
                    return RedirectToAction("Index", "Error");
                }

                UserID = UserID.ToString().Replace(' ', '+');
                UserID = FD_CORE_Cipher.DeCipher(UserID, Configuration["AppSettings:IPrivate_Key"], Configuration["AppSettings:IV_Key"]);

                ProgramID = ProgramID.ToString().Replace(' ', '+');
                ProgramID = FD_CORE_Cipher.DeCipher(ProgramID, Configuration["AppSettings:IPrivate_Key"], Configuration["AppSettings:IV_Key"]);

                MenuID = MenuID.ToString().Replace(' ', '+');
                MenuID = FD_CORE_Cipher.DeCipher(MenuID, Configuration["AppSettings:IPrivate_Key"], Configuration["AppSettings:IV_Key"]);

                DataSet ds = UserSessionDetails.UserAuthenticate(UserID, Configuration["ConnectionStrings:OracleDBString"]);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 && Convert.ToString(ds.Tables[0].Rows[0][0]) == "Success" && ds.Tables[1].Rows.Count > 0)
                {
                    UserBrowserDetails _app = new UserBrowserDetails(HttpContext);
                    SessionBO sessionBO = new SessionBO();
                    sessionBO.EmpCode = Convert.ToString(ds.Tables[1].Rows[0][0]);
                    sessionBO.EmpName = Convert.ToString(ds.Tables[1].Rows[0][1]);
                    sessionBO.Depname = Convert.ToString(ds.Tables[1].Rows[0][2]);
                    sessionBO.Branch = Convert.ToString(ds.Tables[1].Rows[0][3]);
                    sessionBO.Branchname = Convert.ToString(ds.Tables[1].Rows[0][4]);
                    sessionBO.GroupCode = Convert.ToString(ds.Tables[1].Rows[0][5]);
                    sessionBO.Session_ID = Convert.ToInt32(ds.Tables[1].Rows[0][6]);
                    sessionBO.Server_Domain = _app.DomainName;
                    sessionBO.ClientIP_Address = _app.IPAddress;
                    sessionBO.Client_Mac_Address = _app.MacAddress;
                    sessionBO.Server_IP = _app.ServerIp;
                    sessionBO.Active = "true";
                    sessionBO.UserAgent = _app.UserAgent;
                    sessionBO.BrowserMajorVersion = _app.BrowserMajor;
                    sessionBO.BrowserMinorVersion = string.Empty;
                    sessionBO.BrowserType = _app.BrowserType;
                    sessionBO.BrowserVersion = _app.BrowserVersion;
                    sessionBO.RequestedUrl = _app.RequestUrl;
                    sessionBO.ProgramId = ProgramID;
                    sessionBO.MenuId = MenuID;
                    if (sessionBO != null)
                    {
                        DataTable dtFormAccess = new DataTable();

                        dtFormAccess = MenuDetails.GetFormMenuAccess(sessionBO, Configuration["ConnectionStrings:OracleDBString"]);
                        if (dtFormAccess != null && dtFormAccess.Rows.Count > 0)
                        {
                            HttpContext.Session.SetString("ADD", Convert.ToString(dtFormAccess.Rows[0]["ADD_FLG"]));
                            HttpContext.Session.SetString("Save", dtFormAccess.Rows[0]["ADD_FLG"].ToString());
                            HttpContext.Session.SetString("MOD", dtFormAccess.Rows[0]["MOD_FLG"].ToString());
                            HttpContext.Session.SetString("QRY", dtFormAccess.Rows[0]["QRY_FLG"].ToString());
                            HttpContext.Session.SetString("PRT", dtFormAccess.Rows[0]["PRT_FLG"].ToString());
                            HttpContext.Session.SetString("DEL", dtFormAccess.Rows[0]["DEL_FLG"].ToString());
                            HttpContext.Session.SetString("ACCESSLEVEL", dtFormAccess.Rows[0]["ACCESS_LEVEL"].ToString());
                            HttpContext.Session.SetString("FORM_NAME", dtFormAccess.Rows[0]["FORM_NAME"].ToString());
                            HttpContext.Session.SetString("USER_FORM_ACCESS_LEVEL", dtFormAccess.Rows[0]["USER_FORM_ACCESS_LEVEL"].ToString());
                        }
                        else
                        {
                            HttpContext.Session.SetString("ADD", "NO");
                            HttpContext.Session.SetString("Save", "NO");
                            HttpContext.Session.SetString("MOD", "NO");
                            HttpContext.Session.SetString("QRY", "NO");
                            HttpContext.Session.SetString("PRT", "NO");
                            HttpContext.Session.SetString("DEL", "NO");
                            HttpContext.Session.SetString("ACCESSLEVEL", "");
                            HttpContext.Session.SetString("USER_FORM_ACCESS_LEVEL", "");
                            HttpContext.Session.SetString("FORM_NAME", "");
                        }

                        HttpContext.Session.SetObject("UserSessionDetails", sessionBO);
                        FD_UserDetails userDetail = new FD_UserDetails();
                        userDetail.UserId = sessionBO.EmpCode;
                        userDetail.GroupCode = sessionBO.GroupCode;
                        userDetail.EmpName = sessionBO.EmpName;
                        userDetail.DepartmentName = sessionBO.Depname;
                        userDetail.BranchCode = sessionBO.Branch;
                        userDetail.BranchName = sessionBO.Branchname;
                        FD_Menu menu = new FD_Menu();
                        menu = MenuDetails.GetMenuDetails(userDetail, Configuration["ConnectionStrings:OracleDBString"]);
                        var jobj = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                        if (menu.subMenu != null)
                        {
                            string ConsoleURL = Configuration["AppSettings:LoginURL"];
                            HttpContext.Session.SetObject("UserMenuDetails", menu);
                            return RedirectToAction("Index", "FD_CORE_AUTO_RENEWAL_PROCESS");
                        }
                    }
                    else
                    {
                        return RedirectToAction("Index", "Error");
                    }
                }

                return RedirectToAction("Index", "Error");
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        [AllowAnonymous]
        public IActionResult GetMenuDetails()
        {

            string strjson = string.Empty;

            DataSet ds = new DataSet();
            FD_Menu menu = new FD_Menu();
            if (HttpContext.Session.Id != null)
            {
                FD_UserDetails userDetails = new FD_UserDetails();
                SessionBO objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                if (objsession.EmpCode != null)
                {
                    userDetails.UserId = objsession.EmpCode;
                    userDetails.GroupCode = objsession.GroupCode;
                    userDetails.EmpName = objsession.EmpName;
                    userDetails.DepartmentName = objsession.Depname;
                    userDetails.BranchCode = objsession.Branch;
                    userDetails.BranchName = objsession.Branchname;
                    menu = MenuDetails.GetMenuDetails(userDetails, Configuration["ConnectionStrings:OracleDBString"]);
                    if (menu.subMenu != null)
                    {
                        HttpContext.Session.SetObject("UserMenuDetails", menu);
                    }
                    strjson = JsonConvert.SerializeObject(menu);
                }
                else
                {
                    return View("Login");
                }
            }
            else
            {
                return View("Login");
            }
            return Ok(strjson);
        }

        public IActionResult GetSearchmenu(string Search)
        {
            string strjson = string.Empty;

            DataTable dt = new DataTable();
            FD_Menu menu = new FD_Menu();
            FD_UserDetails userDetails = new FD_UserDetails();
            SessionBO objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            if (objsession.EmpCode != null)
            {
                userDetails.UserId = objsession.EmpCode;
                userDetails.GroupCode = objsession.GroupCode;

                menu = MenuDetails.GetSearchmenu(userDetails, Search, Configuration["ConnectionStrings:OracleDBString"]);
                strjson = JsonConvert.SerializeObject(menu.subMenu);
            }

            return Ok(strjson);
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

        public IActionResult Home()
        {
            string HomeUrl = Configuration["AppSettings:ConsoleURL"].ToString();

            if (!string.IsNullOrEmpty(HomeUrl))
            {
                //ClearSession();
                SessionBO objSBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                string UserID = FD_CORE_Cipher.EnCipher(objSBO.Session_ID.ToString(), Configuration["AppSettings:IPrivate_Key"], Configuration["AppSettings:IV_Key"]);
                return RedirectPermanent(HomeUrl + UserID);
            }
            else
                return View();
        }

        public IActionResult LogOut()
        {
            string LogOutUrl = Configuration["AppSettings:LoginURL"].ToString();

            if (!string.IsNullOrEmpty(LogOutUrl))
            {
                ClearSession();
                return RedirectPermanent(LogOutUrl);
            }
            return View();
        }
    }
}
