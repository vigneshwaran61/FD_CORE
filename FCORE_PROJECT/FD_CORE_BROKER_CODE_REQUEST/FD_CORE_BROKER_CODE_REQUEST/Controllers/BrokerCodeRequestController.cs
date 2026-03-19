using Extension;
using FD_CORE_BROKER_CODE_REQUEST.Models;
using FD_CORE_BROKER_CODE_REQUEST_BO;
using FD_CORE_BROKER_MST_BO;
using FD_CORE_BROKER_MST_DAL;
using FD_CORE_USER_SESSION;
using Impersonate;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Secure_FD_DMS.Services;
using System;
using System.Buffers.Text;
using System.Data;
using System.Data.OracleClient;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Transactions;
using System.Xml;
using System.Xml.Linq;

namespace FD_CORE_BROKER_MASTER.Controllers
{
    public class BrokerCodeRequestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        SessionBO objsession = null;
        private readonly IBrokerMaster _IBrokerMaster;

        private readonly IConfiguration Configuration;
        public BrokerCodeRequestController(IConfiguration configuration, IBrokerMaster IBrokerMaster)
        {
            Configuration = configuration;
            _IBrokerMaster = IBrokerMaster;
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
                //if (brokermaster.PageStatus.ToUpper() != "EXISTING")
                //{
                //if()
                    result = _IBrokerMaster.Save_BrokerMaster(brokermaster, sessionBO);
                    //return Ok(result);
                    return Ok(new { result = result });
               // }
                //else
                //{
                //    result = _IBrokerMaster.Update_BrokerMaster(brokermaster, sessionBO);
                //    return Ok(new { result = result });
                //    //return Ok(result);
                //}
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
                result = _IBrokerMaster.ActiveDeActiveBrokerMaster(brokermaster.BrokerCode, brokermaster.Brokerstatus, sessionBO);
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
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        #region GST Registration
        [HttpGet]
        public IActionResult Get_Constitution()
        {
            SessionBO objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            try
            {
                DataSet ds = new DataSet();
                string UsrID = Convert.ToString(objsession.EmpCode);
                ds = _IBrokerMaster.Get_Constitution();
                if (ds != null && ds.Tables[0].Rows.Count > 1)
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "1", Msg = "Success" });
                }
                else
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "0", Msg = "Something Went Wrong" });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public IActionResult Get_Pincode_GST(string Pincode)
        {

            try
            {
                int code = Convert.ToInt32(Pincode);
                DataSet ds = new DataSet();
                ds = _IBrokerMaster.Get_PinCode_GST(Pincode);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "1", Msg = "Success" });
                }
                else
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "0", Msg = "Something Went Wrong" });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public IActionResult GetTaluka(string LocCode)
        {

            try
            {
                DataSet ds = new DataSet();
                ds = _IBrokerMaster.Get_Taluka_GST(LocCode);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "1", Msg = "Success" });
                }
                else
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "0", Msg = "Something Went Wrong" });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public IActionResult GetDistrict(string TalCode)
        {

            try
            {
                DataSet ds = new DataSet();
                ds = _IBrokerMaster.GetDistrict(TalCode);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "1", Msg = "Success" });
                }
                else
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "0", Msg = "Something Went Wrong" });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet]
        public IActionResult GetState(string DistCode)
        {

            try
            {
                DataSet ds = new DataSet();
                ds = _IBrokerMaster.GetState(DistCode);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "1", Msg = "Success" });
                }
                else
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "0", Msg = "Something Went Wrong" });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet]
        public IActionResult GetConfigDetails(string ConfigType)
        {

            try
            {
                DataSet ds = new DataSet();
                string Config_Hdr = Configuration["Config:P_CONFIG_HDR_ABR"].ToString();
                string FormCode = Configuration["Config:P_FORMCODE"].ToString();
                ds = _IBrokerMaster.Get_Config_Details(Config_Hdr, ConfigType, FormCode);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "1", Msg = "Success" });
                }
                else
                {
                    return Ok(new { Res = ds.ToDynamic(), Status = "0", Msg = "Something Went Wrong" });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        public IActionResult Get_GST_Details(string BrokerCode)
        {

            try
            {
                DataSet ds = new DataSet();
             
                ds = _IBrokerMaster.Get_GST_Details(BrokerCode,out string RefMsg);
                if (ds.Tables[0].Rows.Count !=0)
                {
                    return Ok(new { Res = ds.ToDynamic(), MsgOUT=RefMsg, Status = "1", Msg = "Success" });
                }
                else
                {
                    return Ok(new {  MsgOUT = RefMsg, Status = "0", Msg = "Something Went Wrong" });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public IActionResult Insert_GST_Details([FromBody] GST_RegistrationBO ObjGSTRegBO)
        {

            try
            {
                DataSet ds = new DataSet();
              //  int result;
                SessionBO objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                ObjGSTRegBO.P_USER_ID = objsession.EmpCode;
                ObjGSTRegBO.P_IP_ADDRESS = objsession.ClientIP_Address;
                //ObjGSTRegBO.Auth_ID =objsession.EmpCode;
                //ObjGSTRegBO.Auth_Status ="P";
                //ObjGSTRegBO.Auth_DATE = DateTime.Now.ToString();
                //string result = _IBrokerMaster.Insert_GST_Details(ObjGSTRegBO,out string OUTMSg);
                string result = _IBrokerMaster.INSERT_GST(ObjGSTRegBO,out string OUTMSg);
                if (result !=null)
                {
                    return Ok(new { Status = "1", Msg = OUTMSg, res=result,gastinstatus = ObjGSTRegBO.P_GST_STATE_CODE });
                }
                else
                {
                    return Ok(new {  Status = "0", Msg = OUTMSg });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        #region DMS Upload

        [HttpPost]
        public IActionResult SaveData([FromHeader] KYCUploadBO formData)
        {

            SessionBO session = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            ImpersonateUser _imp = new ImpersonateUser();
            string nasUserId = Configuration["FS_key:DocUserID"];
            string nasPassword = Configuration["FS_key:DocPWD"];
            string DocPath = Configuration["FS_key:DocPath"];
            bool toUpdDMS = Convert.ToBoolean(Configuration["FS_key:toUpdDMS"]);
            Int64 MaxFileSize = Convert.ToInt64(Configuration["FS_key:FileSize"]);
            //  List<BeneficiaryFile> objBMylist = new List<BeneficiaryFile>();
            // List<EntityFile> objEMylist = new List<EntityFile>();
            string Result = "TRUE";
            bool fileflag = false;


            using (var ms = new MemoryStream())
            {
                formData.DocFile.CopyTo(ms);
                var fileBytes = ms.ToArray();
                formData.CKYCImageData = Convert.ToBase64String(fileBytes);
            }
            //foreach (var obj in obj)
            //{
            var FilName =  formData.CKYCDocType + "." + formData.CKYCImageExtension;
                var provider = new FileExtensionContentTypeProvider();
                //EntityFile formDataEF = new EntityFile();
                if (!provider.TryGetContentType(FilName, out string contentType))
                {
                    contentType = "application/octet-stream";
                }
                if (formData.CKYCImageData == null)
                {
                    return Ok(new { status = 0, msg = "Please select file to upload." });
                }
                //ErrorLog("Entity loop FileName :" + FilName, session);
                if (formData.CKYCImageExtension.ToLower() != "jpg" && formData.CKYCImageExtension.ToLower() != "jpeg" && formData.CKYCImageExtension.ToLower() != "pdf" && formData.CKYCImageExtension.ToLower() != "tiff" && formData.CKYCImageExtension.ToLower() != "tif")
                {
                    return Ok(new { status = 0, msg = "File should be in jpg/jpeg/pdf/tif/tif format." });
                }

                if (formData.CKYCImageData.Length > MaxFileSize)
                {
                    var val = 20000000 / 2000000;
                    return Ok(new { status = 0, msg = "Selected document could not be uploaded. Exceeding the maximum file size of" + val + "MB !!" });
                }

           // }


        
            
            //using (var connection = new OracleConnection())
           // {
             //   connection.Open();
               // var transaction = connection.BeginTransaction();
                try
                {
                    String lE_FOLIO_NO = string.Empty;
                    #region /*entity data and docdata*/

                    //  string Entityresult = _INON_INDIVIDUAL_CKYC_DATA.SaveEntityData(formData, session, connection, transaction, ref lE_FOLIO_NO);
                    //if (Entityresult.Contains("Successfully"))
                    //{
                    DMSRespBO respBO = new DMSRespBO();
                    Result = "TRUE";
                    //foreach (var item in formData.)
                    //{
                        // ErrorLog("Entity Doc formDataect Category : " + item.CKYCCategory + " FileName :" + item.CKYCFileName + " Doctype :" + item.CKYCDocType + " Extension :" + item.CKYCImageExtension, session);
                        var filepath = "";
                        EntityFile formDataEF = new EntityFile();
                        formDataEF.E_FilePath = DocPath;
                        formDataEF.E_FileName = formData.CKYCFileName;
                        formDataEF.E_CKYCRelTypeCount = "01";
                        formDataEF.E_DocType = formData.CKYCDocType;
                        formDataEF.E_DocSubType = formData.CKYCDocSubType;
                        formDataEF.E_DOC_Number = formData.CKyc_ID_Number;
                        formDataEF.E_DOC_Expiry_Date = formData.CKyc_ID_Expiry_Date;
                        formDataEF.E_CKCYCategory = formData.CKYCCategory;
                        formDataEF.E_CKCYDocCode = formData.CKYCDocCode;
                        formDataEF.E_DMSId = formData.CKYCDMSId;
                        formDataEF.E_DmsURL = (formData.CKYCDmsURL != null && formData.CKYCDmsURL != "null") ? DecryptFilePath(formData.CKYCDmsURL) : "";
                        formDataEF.E_IsMasked = formData.CKYCISMASKED;

                //Data come from CkYC cersai
                if ((formData.CKYCDMSId == null || formData.CKYCDMSId == "undefined") && formData.CKYCImageData != null)
                {
                    string SequenceNo = DateTime.Now.ToString("dd/MM/yyyy") + DateTime.Now.ToString("hh:mm:ss");
                    SequenceNo = SequenceNo.Replace("-", "");
                    SequenceNo = SequenceNo.Replace(":", "");
                    SequenceNo = SequenceNo.Replace("/", "");
                    var DocName = formData.CKYCDocType + "_" + SequenceNo + "." + formData.CKYCImageExtension;
                    
                    var FullNasPath = Path.Combine(DocPath, DocName);
                    formDataEF.E_FilePath = FullNasPath;
                    formDataEF.E_FileName = DocName;
                    //var NasPath = Path.Combine(DocPath, formData.CkyCFolio_No);
                    var NasPath = Path.Combine(DocPath);
                    var byteArray = Convert.FromBase64String(formData.CKYCImageData);

                    WindowsIdentity.RunImpersonated(_imp.Login(Configuration["FS_key:Domain"], nasUserId, nasPassword), () =>
                    {
                        if (!Directory.Exists(NasPath))
                        {
                            Directory.CreateDirectory(NasPath);
                        }

                        System.IO.File.WriteAllBytes(FullNasPath, byteArray);
                        fileflag = true;
                    });


                    //var byteArry = Convert.FromBase64String(Base64);
                    formDataEF.E_FilePath = NasPath;
                    formDataEF.Appl_No = formData.CKyc_ID_Number;
                    DMSApiCal formDataApi = new DMSApiCal(Configuration);
                    DMS_FD_KYC_Document_Req_BO reqBO = new DMS_FD_KYC_Document_Req_BO();
                    reqBO.CommonFields = new DMS_FD_Common_Fields();
                    reqBO.Application_Number = formData.CKyc_ID_Number;
                    reqBO.CommonFields.FileExtension = formData.CKYCImageExtension;
                    reqBO.CommonFields.DocumentName = DocName;
                    reqBO.CommonFields.comment = "Document Uploaded for" + " " + formData.CKYCFileName.ToString();
                    reqBO.CommonFields.FilePath = byteArray;
                    //reqBO.CommonFields.FileName = formData.CKYCFileName;
                    reqBO.CommonFields.FileName = DocName;
                    reqBO.Document_Subtype = formData.CKYCDocSubType;
                    reqBO.Document_Type = formData.CKYCDocType;
                    reqBO.Holder_Type = "01";
                    reqBO.Source_Type = "FDCORE";
                    reqBO.Source_SubType = "BrokerCodeRequest";
                    DMS objDMS = new DMS(Configuration);
                    reqBO.CommonFields.IsFilePath_NASPath = FullNasPath;
                    string result = string.Empty;
                    if (toUpdDMS)
                    {
                         result = objDMS.UploadKYCDocumentInDMS(reqBO);
                    }
                    DMSRespBO resBO1 = new DMSRespBO();
                    if (!string.IsNullOrEmpty(result))
                    {
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(result);
                        XmlNode messageNode = xmlDoc.SelectSingleNode("//message");
                        string message = messageNode.InnerText;

                        if (Convert.ToString(xmlDoc.SelectSingleNode("//statusCode").InnerText).Equals("0"))
                        {
                            XmlNode documentIndexNode = xmlDoc.SelectSingleNode("//documentIndex");
                            string documentIndex = documentIndexNode.InnerText;
                            //HttpContext.Session.SetString("New_DMS_DOC_ID", documentIndex);
                            if (resBO1 != null)
                            {
                                resBO1.dmsDocId = documentIndex;
                                resBO1.dmsURL = Configuration["DMS_API:UAT:DMS_ADD_Document"].ToString(); 
                            }
                            string resultEDoc = _IBrokerMaster.SaveEntityDocData(formDataEF, resBO1, session);
                            if (!resultEDoc.Contains("Successfully"))
                            {
                                if (resultEDoc == null)
                                {
                                    //transaction.Rollback();
                                    return Ok(new { status = 0, Result = "Error occur while saving entity document" });
                                }
                                else
                                {
                                    //transaction.Rollback();
                                    return Ok(new { status = 0, Result = resultEDoc });
                                }
                            }

                            return Ok(new { Status = "SUCCESS", Result = "Document uploaded successfully", flag = fileflag });
                        }
                        else
                        {
                            //return Ok(new { Status = "SUCCESS", Result = "Document uploaded Failed" });
                            return Ok(new { Status = "SUCCESS", Result = "Document uploaded successfully", flag = fileflag });
                        }
                        // }

                        //string resultEDoc = _INON_INDIVIDUAL_CKYC_DATA.SaveEntityDocData(obj, objEF, session, connection, transaction);
                        //if (!resultEDoc.Contains("Successfully"))
                        //{
                        //    if (resultEDoc == null)
                        //    {
                        //        transaction.Rollback();
                        //        return Ok(new { status = 0, msg = "Error occur while saving entity document" });
                        //    }
                        //    else
                        //    {
                        //        transaction.Rollback();
                        //  return Ok(new { status = 0, });
                        //    }
                        //}


                    }
                    else
                    {
                        resBO1.dmsDocId = string.Empty;
                        string resultEDoc = _IBrokerMaster.SaveEntityDocData(formDataEF, resBO1, session);
                        
                    }
                }
                //    }
                //else
                //{
                //    transaction.Rollback();
                //    return Ok(new { status = 0, msg = Entityresult });
                //}

                #endregion

                return Ok(new { Status = 1, Result = "Document Uploaded Successfully ", flag = fileflag });
                // transaction.Commit();
            }
                catch (Exception)
                {
                   // transaction.Rollback();
                   return Ok(new { Status = 0, Result = "Something went wrong" });
                    //return Ok(new { Status = 1, Result = "Document uploaded successfully" });
                }
           // }

            

        }
        private byte[] IV =
       {
            0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
            0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16
        };
        public string DecryptFilePath(string encryptedPath)
        {
            using (Aes aesAlg = Aes.Create())
            {
                //aesAlg.Key = Encoding.UTF8.GetBytes(key);
                //aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                const string passphrase = "Sup3rS3curePass!";
                aesAlg.Key = DeriveKeyFromPassword(passphrase);
                aesAlg.IV = IV;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(encryptedPath)))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }
        private byte[] DeriveKeyFromPassword(string password)
        {
            var emptySalt = Array.Empty<byte>();
            var iterations = 1000;
            var desiredKeyLength = 16; // 16 bytes equal 128 bits.
            var hashMethod = HashAlgorithmName.SHA384;
            return Rfc2898DeriveBytes.Pbkdf2(Encoding.Unicode.GetBytes(password),
                                             emptySalt,
                                             iterations,
                                             hashMethod,
                                             desiredKeyLength);
        }

        public void ErrorLog(string ErrorMessage, SessionBO objsession)
        {
            FileStream file = null;
            StreamWriter sw = null;
            StringBuilder sbLogMessage = new StringBuilder();
            try
            {

                sbLogMessage.AppendLine();
                sbLogMessage.AppendLine("****************Script Error****************");
                sbLogMessage.AppendLine("Error Date: " + DateTime.Now.ToString());
                sbLogMessage.AppendLine("Created By: " + objsession.EmpCode);
                sbLogMessage.AppendLine("Created By UName: " + objsession.EmpName);
                //sbLogMessage.AppendLine("Created Type: " + objsession.CreatedType);
                //sbLogMessage.AppendLine("Source: " + objsession.FormCode);
                //sbLogMessage.AppendLine("Error log : Script Error");
                sbLogMessage.AppendLine("Error Message : " + ErrorMessage);


                string ErrorLogFilePath = Configuration["AppSettings:ErrorLogFilePath"];

                //if (string.IsNullOrEmpty(ErrorLogFilePath))
                //{
                //    return;
                //}

                if (!Directory.Exists(ErrorLogFilePath.Trim()))
                {
                    Directory.CreateDirectory(ErrorLogFilePath);
                }

                string logFile = ErrorLogFilePath + @"\" + System.DateTime.Now.ToString("dd_MM_yyyy") + ".txt";

                using (file = new FileStream(logFile, FileMode.Append, FileAccess.Write, FileShare.Read))
                {
                    using (sw = new StreamWriter(file, Encoding.Unicode))
                    {
                        sw.WriteAsync(sbLogMessage.ToString());
                    }
                }
            }
            catch (IOException)
            {
                if (sw != null)
                {
                    sw.Close(); sw.Dispose();
                }
                if (file != null)
                {
                    file.Close(); file.Dispose();
                }
                if (sbLogMessage != null)
                {
                    sbLogMessage.Clear(); sbLogMessage = null;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                if (sw != null)
                {
                    sw.Close();
                    sw.Dispose();
                }
                if (file != null)
                {
                    file.Close();
                    file.Dispose();
                }
                if (sbLogMessage != null)
                {
                    sbLogMessage.Clear();
                }
            }
        }
        [HttpGet]
        public IActionResult Get_Brkoer_ID(string BrokerCode)
        {

            try
            {
                DataSet ds = new DataSet();

                int result = _IBrokerMaster.GetBrokerID(BrokerCode,out string RefMsg);
                if (result !=null)
                {
                    return Ok(new { MsgOUT = RefMsg, Status = "1", Msg = "Success" });
                }
                else
                {
                    return Ok(new { MsgOUT = RefMsg, Status = "0", Msg = "Something Went Wrong" });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

    }
}
