using Extension;
using FD_CORE_BROKER_MST_BO;
using FD_CORE_BROKER_MST_DAL;
using FD_CORE_USER_SESSION;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace FD_CORE_BROKER_MASTER.Controllers
{
    public class BrokerMasterController : Controller
    {

        SessionBO objsession = null;
        private readonly IBrokerMaster _IBrokerMaster;

        private readonly IConfiguration Configuration;
        public BrokerMasterController(IConfiguration configuration, IBrokerMaster IBrokerMaster)
        {
            Configuration = configuration;
            _IBrokerMaster = IBrokerMaster;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ModalCode(string strcode)
        {

            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.SelectCode(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ActionResult GetPaymentType()
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.GetPaymentType(sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public ActionResult GetAccountType()
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.GetAccountType(sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public ActionResult GetADO()
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.GetADO(sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public ActionResult GetBrokerStatus()
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.GetBrokerStatus(sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public ActionResult getAddProof()
        {
            try
            {

                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.getAddProof(sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ActionResult getIDProof()
        {
            try
            {

                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.getIDProof(sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public ActionResult GetFormAccess()
        //{
        //    DataTable dt = new DataTable();
        //    UserDetails userDetails = new UserDetails();
        //    SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");

        //    if (sessionBO != null)
        //    {
        //        userDetails.UserId = sessionBO.EmpCode;
        //        userDetails.GroupCode = sessionBO.GroupCode;
        //        dt = _IBrokerMaster.GetFormAccess(userDetails);

        //        if (dt.Rows.Count > 0)
        //        {
        //            sessionBO.Add = Convert.ToInt16(dt.Rows[0]["ADD_FLG"].ToString() == "YES" ? 1 : 0);
        //            sessionBO.Save = Convert.ToInt16(dt.Rows[0]["ADD_FLG"].ToString() == "YES" ? 1 : 0);
        //            sessionBO.Modify = Convert.ToInt16(dt.Rows[0]["MOD_FLG"].ToString() == "YES" ? 1 : 0);
        //            sessionBO.Query = Convert.ToInt16(dt.Rows[0]["QRY_FLG"].ToString() == "YES" ? 1 : 0);
        //            sessionBO.PRT = Convert.ToInt16(dt.Rows[0]["PRT_FLG"].ToString() == "YES" ? 1 : 0);
        //            sessionBO.Access_Level = Convert.ToInt16(dt.Rows[0]["ACCESS_LEVEL"].ToString() == "YES" ? 1 : 0);
        //            sessionBO.USER_FORM_ACCESS_LEVEL = dt.Rows[0]["USER_FORM_ACCESS_LEVEL"].ToString();

        //            HttpContext.Session.SetObject("UserSessionDetails", sessionBO);
        //        }
        //        return Ok(dt.ToDynamic());
        //    }[FromBody
        //    else
        //    {
        //        return RedirectToAction("Error", "Expire");
        //    }
        //}

        public IActionResult Save_BrokerMaster([FromBody] BrokerMaster_Bo brokermaster)
        {
            try
            {
                //BrokerMaster  objbrokermaster = JsonConvert.DeserializeObject<BrokerMaster>(brokermaster);
                string result = string.Empty;
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                //brokermaster.Userid = HttpContext.Session.GetString("EmpCode");
                if (brokermaster.PageStatus.ToUpper() != "EXISTING")
                {
                    result = _IBrokerMaster.Save_BrokerMaster(brokermaster, sessionBO);
                    //return Ok(result);
                    return Ok(new { result = result });
                }
                else
                {
                    result = _IBrokerMaster.Update_BrokerMaster(brokermaster, sessionBO);
                    return Ok(new { result = result });
                    //return Ok(result);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public IActionResult Save_VerifyAnddedupeResult([FromBody] BrokerMaster_Bo brokermaster)
        //{
        //   // string OutptMsg = string.Empty;
        //    string result = string.Empty;
        //    SessionBO objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");

        //    result = _IBrokerMaster.Save_VerifyAnddedupeResult(brokermaster, objsession);
        //    if (result != "null")//&& result!=0
        //    {
        //        return Ok(new { result = result });

        //    }
        //    //else
        //    //{
        //    //    return Ok(new { Status = "0", URL = "" });
        //    //}
        //}
        public IActionResult Save_VerifyAnddedupeResult([FromBody] BrokerMaster_Bo brokermaster)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                string result = string.Empty;
                result = _IBrokerMaster.Save_VerifyAnddedupeResult(brokermaster, sessionBO);
                if (result != "null")//&& result!=0
                {
                    return Ok(new { Status = "1", result = result });

                }
                else
                {
                    return Ok(new { Status = "0", });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public IActionResult ActiveDeactiveBrokMaster([FromBody] BrokerMaster_Bo brokermaster)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                string result = string.Empty;
                result = _IBrokerMaster.ActiveDeActiveBrokerMaster(brokermaster.BrokerCode,brokermaster.Brokerstatus, sessionBO);
                return Ok(new { result = result });
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public IActionResult CodeQuery(string strcode)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.CodeQuery(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public IActionResult SelectModalTaxStatus(string strcode)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.SelectTaxStatus(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public IActionResult SelectModalbranch(string strcode)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.SelectBranch(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public IActionResult ModalGroupCD(string strcode)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.SelectGroupCD(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public IActionResult ModalBankMICR(string strcode)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.SelectBankMICR(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public IActionResult ModalState(string strcode)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.SelectState(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public IActionResult ModalRmCode(string strcode)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.SelectRMCode(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public IActionResult ModalEmpSapCode(string strcode)
        {
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                DataTable dt = new DataTable();
                dt = _IBrokerMaster.SelectEmpCode(strcode, sessionBO);
                return Ok(dt.ToDynamic());
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public IActionResult ValidatePan(string PanNo, string ItaxStatus)
        {
            string result;
            try
            {
                SessionBO sessionBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                result = _IBrokerMaster.ValidatePan(PanNo, ItaxStatus, sessionBO);
                return Ok(new {data = result});
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
