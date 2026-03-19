using DataAccessLayer;
using Extension;
using FD_CORE_USER_SESSION;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.Data;
using System.Globalization;

namespace FD_CORE_EP_RENEWAL_PROCESS.Controllers
{
    public class FD_CORE_CPTP_RENEWAL_PROCESSController : Controller
    {
        private readonly IConfiguration Configuration;
        private readonly IFD_CORE_CPTP_RENEWAL_PROCESS _IFD_CORE_CPTP_RENEWAL_PROCESS;
        public FD_CORE_CPTP_RENEWAL_PROCESSController(IFD_CORE_CPTP_RENEWAL_PROCESS IFD_CORE_CPTP_RENEWAL_PROCESS, IConfiguration Configuration)
        {
            _IFD_CORE_CPTP_RENEWAL_PROCESS = IFD_CORE_CPTP_RENEWAL_PROCESS;
            this.Configuration = Configuration;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult DepSession()
        {
            String DepNo = string.Empty;
            SessionBO Objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            DateTime now = DateTime.Now;
            string ReceivedDate = now.ToString(string.Format("dd/MM/yyyy"));
            //string ModifiedDate = now.ToString(string.Format("dd/MM/yyyy"));
            return Ok(new { result = Objsession.EmpCode, ReceivedDate });

        }

        [HttpPost]
        public IActionResult FunctionValidate([FromBody] string P_END_ENTRY_DATE)
        {
            SessionBO Objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            string OutptMsg = string.Empty;

            _IFD_CORE_CPTP_RENEWAL_PROCESS.FunctionValidate(P_END_ENTRY_DATE, ref OutptMsg);
            if (OutptMsg != "null")
            {
                return Ok(new { Status = "1", Data = OutptMsg });

            }
            else
            {
                return Ok(new { Status = "0", Data = OutptMsg });
            }
        }

        [HttpPost]
        public IActionResult ValidateProcess([FromBody] string P_END_ENTRY_DT)
        {
            SessionBO Objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            string OutptMsg = string.Empty;
            string OutptMsg1 = string.Empty;

            _IFD_CORE_CPTP_RENEWAL_PROCESS.ValidateProcess(P_END_ENTRY_DT, Objsession.EmpCode, ref OutptMsg,ref OutptMsg1);
            if (OutptMsg1 != "null")
            {
                return Ok(new { Status = "1", Data = OutptMsg1 });

            }
            else
            {
                return Ok(new { Status = "0", Data = OutptMsg });
            }
        }

        [HttpPost]
        public IActionResult CptpReversalProcessData([FromBody] string P_END_ENTRY_DT, string EmpCode)
        {
            SessionBO Objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            DateTime now = DateTime.Now;
           
            string OutptMsg = string.Empty;
            string P_CTRL_SHEET = string.Empty;
            
            int result = 0;

            result = _IFD_CORE_CPTP_RENEWAL_PROCESS.CptpReversalProcessData(P_END_ENTRY_DT, Objsession.EmpCode, ref OutptMsg, ref P_CTRL_SHEET);

            if (result == -1)
            {
                return Ok(new { Status = "1", Data = OutptMsg, P_CTRL_SHEET = P_CTRL_SHEET });

            }
            else
            {
                return Ok(new { Status = "0", Data = OutptMsg, P_CTRL_SHEET = P_CTRL_SHEET });
            }
        }


        public IActionResult ExportExcel( )
        {
          //  string filePath = Configuration["AppSettings:ExcelPath"];
            string filePath = "";
            DataTable Dt = new DataTable();
            SessionBO objsession = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
            //string OutptMsg = string.Empty;
            string P_EXP_TO_EXL = string.Empty;
            var totalReocrds = 0;
            try
            {

                DataSet ds = _IFD_CORE_CPTP_RENEWAL_PROCESS.ExportExcel(ref P_EXP_TO_EXL);
                if ( Dt.Rows.Count >= 0)
                {
                    ExcelPackage.LicenseContext = LicenseContext.Commercial;

                    using (var memoryStream = new MemoryStream())
                    {

                        var excelPackage = new ExcelPackage(memoryStream);
                        DataTable dtIncremented = new DataTable();
                        var worksheet = excelPackage.Workbook.Worksheets.Add("CPTP RENEWAL " + "_EXL");
                        worksheet.Cells["A1:C1"].Merge = true;
                        worksheet.Cells["A1"].Value = "MAHINDRA AND MAHINDRA FINANCIAL SERVICES LTD";
                        worksheet.Cells["F1:G1"].Merge = true;
                        worksheet.Cells["F1"].Value = "REPORT RUN DATE:";
                        
                        var newdate = DateTime.Now.ToShortDateString();
                        var NewCurrentDate = DateTime.ParseExact(newdate, "dd-MM-yyyy", CultureInfo.InvariantCulture).ToString("dd-MM-yyyy");
                       
                        worksheet.Cells[1, 8].Value = NewCurrentDate;
                        worksheet.Cells["A2"].Value = "FD EP RENEWAL DEPOSIT DETAILS-FROM DATE:";
                        //var BothDate = DateTime.ParseExact(Obj_Kyc_Pending_List_Bo.START_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("dd-MMM-yyyy") + " To " + DateTime.ParseExact(Obj_Kyc_Pending_List_Bo.END_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("dd-MMM-yyyy");

                        // worksheet.Cells["B2"].Value = BothDate;

                        //var tobetween = "TO";
                        // worksheet.Cells["D2"].Value = tobetween;

                        if (ds.Tables.Count > 0)
                        {
                            totalReocrds = ds.Tables[0].Rows.Count;
                            if (totalReocrds > 0)
                            {
                                if (ds.Tables[0].Columns.Contains("SR NO"))
                                {
                                    ds.Tables[0].Columns.Remove("SR NO");
                                }

                                DataColumn dc = new DataColumn("SR NO");
                                dc.AutoIncrement = true;
                                dc.AutoIncrementSeed = 1;
                                dc.AutoIncrementStep = 1;
                                dc.DataType = typeof(Int32);
                                dtIncremented.Columns.Add(dc);

                                dtIncremented.BeginLoadData();

                                DataTableReader dtReader = new DataTableReader(ds.Tables[0]);
                                dtIncremented.Load(dtReader);

                                dtIncremented.EndLoadData();

                            }
                        }
                        worksheet.Cells[3, 1].LoadFromDataTable(ds.Tables[0], true);

                        var count = ds.Tables[0].Rows.Count;
                        int i;
                        var increase = 4;
                        string ded;
                        for (i = 0; i < count; i++)
                        {
                            ded = string.Empty;
                            ded = ds.Tables[0].Rows[i][9].ToString();

                            worksheet.Cells[increase, 10].Value = ded;
                            increase++;
                        }

                        //string dateformat = "dd-MMM-yyyy";
                        //worksheet.Column(3).Style.Numberformat.Format = dateformat;
                        //worksheet.Column(8).Style.Numberformat.Format = dateformat;
                        //worksheet.Column(12).Style.Numberformat.Format = dateformat;
                        //worksheet.Column(19).Style.Numberformat.Format = dateformat;
                        //worksheet.Column(30).Style.Numberformat.Format = dateformat;
                        //worksheet.Column(37).Style.Numberformat.Format = dateformat;
                        //worksheet.Column(38).Style.Numberformat.Format = dateformat;
                        //worksheet.DefaultRowHeight = 18;
                        //worksheet.Column(2).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                        //worksheet.Column(6).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                        //worksheet.Column(7).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.DefaultColWidth = 20;

                        var filename = "CPTPRENEWAL_ " + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xlsx";
                        filePath = filePath + filename;
                        var fileContent = excelPackage.GetAsByteArray();

                        System.IO.File.WriteAllBytes(filePath, fileContent);

                        HttpContext.Session.Remove("DownloadExcel_FileManager");
                        HttpContext.Session.Remove("FilePath");
                       
                        HttpContext.Session.SetObject("DownloadExcel_FileManager", fileContent);
                        FileInfo file = new FileInfo(filePath);
                        if (file.Exists)
                        {
                            file.Delete();
                        }
                        HttpContext.Session.SetString("FilePath", filename); // It show only filename on browser
                        return Ok(new { filePath, fileContent, Status = 1, Message = "Success" });

                    }
                }
               
                else
                {

                }
                return Ok(new { Status = 0, Message = "Fail", Data = "No Data found..!!" });
            }
            catch (Exception ex)
            {
                return Ok(new { Status = "0", Message = "Error", data = "Some thing went wrong..!!" });
            }
        }

        public ActionResult Download()
        {
            var ExcelData = HttpContext.Session.GetObject<byte[]>("DownloadExcel_FileManager");
            if (ExcelData != null)
            {
                var FileNamefromPath = HttpContext.Session.GetString("FilePath");
                var filename = Path.GetFileName(FileNamefromPath);
                return File(ExcelData, "application/octet-stream", filename);

            }
            else
            {
                return BadRequest();
            }

        }

        [HttpGet, Route("FD_CORE_CPTP_RENEWAL_PROCESS/QuitClick")]
        public IActionResult QuitClick()
        {
            string HomeUrl = Configuration["AppSettings:ConsoleURL"].ToString();

            if (!string.IsNullOrEmpty(HomeUrl))
            {
                //ClearSession();
                SessionBO objSBO = HttpContext.Session.GetObject<SessionBO>("UserSessionDetails");
                string UserID = FD_CORE_Cipher.EnCipher(objSBO.Session_ID.ToString(), Configuration["AppSettings:IPrivate_Key"], Configuration["AppSettings:IV_Key"]);
                return Ok(new { validRespose = true, msg = (HomeUrl + UserID) });
            }
            else
                return Ok(new { validRespose = false, msg = "" });
        }
    }
}
