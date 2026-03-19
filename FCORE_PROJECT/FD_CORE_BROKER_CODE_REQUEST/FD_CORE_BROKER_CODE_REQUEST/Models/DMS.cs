using FD_CORE_BROKER_CODE_REQUEST_BO;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Secure_FD_DMS.Services
{
    public class DMS
    {
        private readonly IConfiguration _IConfiguration;
        
        public DMS(IConfiguration IConfiguration)
        {
            _IConfiguration = IConfiguration;
        }
 
        public string ConnectDMSServer()
        {
            try
            {
                string DMS_Connect_API_URL = string.Empty;
                string CabinetName, Username, Password;

                string DMSEnvironment = _IConfiguration["DMS_Server"].ToString();
                CabinetName = Username = Password = string.Empty;

                if (DMSEnvironment == "UAT" || DMSEnvironment == "DEV")
                {
                    DMS_Connect_API_URL = _IConfiguration["DMS_API:UAT:Connect_DMS_Cabinet"].ToString();
                    CabinetName = _IConfiguration["DMS_Details:UAT:CabinetName"];
                    Username = _IConfiguration["DMS_Details:UAT:UserId"];
                    Password = _IConfiguration["DMS_Details:UAT:Password"];
                }
                else if (DMSEnvironment == "LIVE")
                {
                    DMS_Connect_API_URL = _IConfiguration["DMS_API:PROD:Connect_DMS_Cabinet"].ToString();
                    CabinetName = _IConfiguration["DMS_Details:PROD:CabinetName"];
                    Username = _IConfiguration["DMS_Details:PROD:UserId"];
                    Password = _IConfiguration["DMS_Details:PROD:Password"];
                }


                string XMLInputString = "<NGOExecuteAPIBDO><inputXML><![CDATA[<NGOConnectCabinet_Input><Option>NGOConnectCabinet</Option><UserExist>Y</UserExist>" +
                "<CabinetName>" + CabinetName + "</CabinetName><UserName>" + Username +
                "</UserName><UserPassword>" + Password + "</UserPassword>" +
                "</NGOConnectCabinet_Input>]]></inputXML></NGOExecuteAPIBDO>";

                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
                HttpResponseMessage response = client.PostAsync(new Uri(DMS_Connect_API_URL),
                    new StringContent(XMLInputString, Encoding.UTF8, "application/xml")).Result;
                string strResponse = string.Empty;
                if (response.IsSuccessStatusCode)
                {

                    strResponse = response.Content.ReadAsStringAsync().Result;
                }

                return strResponse;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

      
        public string UploadKYCDocumentInDMS(DMS_FD_KYC_Document_Req_BO dMS_FD_KYC_Document_Req_BO)
        {
            try
            {
                string response, XMLInputString = string.Empty;
                string DMS_ADDDOC_API_URL, CabinetName, Username, Password;
                bool IsDBLogging, IsJSON_Text;
                DMS_ADDDOC_API_URL =  CabinetName = Username = Password = string.Empty;
                CabinetName = _IConfiguration["DMS_Details:UAT:CabinetName"];
                Username = _IConfiguration["DMS_Details:UAT:UserId"];
                Password = _IConfiguration["DMS_Details:UAT:Password"];
                dMS_FD_KYC_Document_Req_BO.Holder_Type_IndexId = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:KYC_DocumentDataField:Holder_Type_Index"].ToString());
                dMS_FD_KYC_Document_Req_BO.Source_SubType_IndexId = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:KYC_DocumentDataField:Source_SubType_Index"].ToString());
                dMS_FD_KYC_Document_Req_BO.Source_Type_IndexId = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:KYC_DocumentDataField:Source_Type_Index"].ToString());
                dMS_FD_KYC_Document_Req_BO.Document_Subtype_IndexId = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:KYC_DocumentDataField:Document_Subtype_Index"].ToString());
                dMS_FD_KYC_Document_Req_BO.Application_Number_IndexId = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:KYC_DocumentDataField:Application_Number_Index"].ToString());
                dMS_FD_KYC_Document_Req_BO.Document_Type_IndexId = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:KYC_DocumentDataField:Document_Type_Index"].ToString());
                dMS_FD_KYC_Document_Req_BO.CommonFields.DataDefName = _IConfiguration["DMS_Details:UAT:KYC_DocumentDataField:Data_Def_Name"].ToString();
                dMS_FD_KYC_Document_Req_BO.CommonFields.DataDefIndex = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:KYC_DOC_DATA_DEF_INDEX"].ToString());
                dMS_FD_KYC_Document_Req_BO.CommonFields.FolderIndex = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:MMFSL_FD_KYC_DOCUMENT"].ToString());
                dMS_FD_KYC_Document_Req_BO.CommonFields.ParentFolderIndex = Convert.ToInt32(_IConfiguration["DMS_Details:UAT:ParentFolderIndex"].ToString());
                GetKYCInputString(ref XMLInputString, dMS_FD_KYC_Document_Req_BO, CabinetName, Username, Password);
                string DMS_AddDocumentAPI = _IConfiguration["DMS_API:UAT:DMS_ADD_Document"].ToString();
                // string hrdrsq = FD_INT_API_CALL_LOG.API_RequestLog.SaveRequestLog(XMLInputString, dMS_FD_KYC_Document_Req_BO.Application_Number, "UploadKYCDocumentInDMS", string.Empty, DMS_AddDocumentAPI, string.Empty, string.Empty, string.Empty, string.Empty, dMS_FD_KYC_Document_Req_BO.Remarks, "MF_FD_NEW_DMS_API", "MF_FD_NEW_DMS_API", "SaveToDMSController", dMS_FD_KYC_Document_Req_BO.Source, dMS_FD_KYC_Document_Req_BO.Source_Type, dMS_FD_KYC_Document_Req_BO.Source_SubType, conn, dMS_FD_KYC_Document_Req_BO.CreatedBy, dMS_FD_KYC_Document_Req_BO.SessionId, IsDBLogging, IsJSON_Text);

                //var fileBytes = null;
                byte[] fileBytes = null;
                fileBytes= dMS_FD_KYC_Document_Req_BO.CommonFields.FilePath;

                
               
                
                var Params = new Dictionary<string, string> { { "NGOAddDocumentBDO", XMLInputString } };
                response = UploadFilesToServer(new Uri(DMS_AddDocumentAPI), Params, dMS_FD_KYC_Document_Req_BO.CommonFields.FileName,
                "application/octet-stream", fileBytes);
               



                return response;



            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

             public DataSet ConvertXMLtoDataset(string XMLResponse)
        {
            try
            {
                DataSet ds = new DataSet();
                if (!string.IsNullOrWhiteSpace(XMLResponse))
                {
                    StringReader theReader = new StringReader(XMLResponse);
                    ds.ReadXml(theReader);
                }
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

 
        private void GetKYCInputString(ref string XMLInputString, DMS_FD_KYC_Document_Req_BO dMS_FD_KYC_Document_Req, string CabinetName, string Username, string Password)
        {
            try
            {

             //   XMLInputString = "<NGOAddDocumentBDO><cabinetName>dms</cabinetName><folderIndex>102545</folderIndex><documentName>PHOTO</documentName><userDBId></userDBId><volumeId>1</volumeId><accessType>S</accessType><createdByAppName>jpg</createdByAppName><enableLog>Y</enableLog><FTSFlag>PP</FTSFlag><userName>fd.dms@mahfin.com</userName><userPassword>mfsl@123</userPassword><comment>Document Uploaded forFDCORE_NI</comment><NGOAddDocDataDefCriterionBDO><dataDefIndex>653</dataDefIndex><dataDefName>NI</dataDefName><NGOAddDocDataDefCriteriaDataBDO><indexId>1180</indexId> <indexType>S</indexType><indexValue>01</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>1179</indexId><indexType>S</indexType><indexValue>NI</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>1178</indexId><indexType>S</indexType><indexValue>NI</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>1177</indexId><indexType>S</indexType><indexValue>PhotoGraph</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>1176</indexId> <indexType>S</indexType><indexValue>PHOTO</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>1175</indexId><indexType>S</indexType><indexValue>100001</indexValue></NGOAddDocDataDefCriteriaDataBDO></NGOAddDocDataDefCriterionBDO><NGOAddDocKeywordsCriterionBDO><Keyword></Keyword><Keyword>jpg</Keyword></NGOAddDocKeywordsCriterionBDO></NGOAddDocumentBDO>";
          XMLInputString = "<NGOAddDocumentBDO><cabinetName>dmsuat</cabinetName><folderIndex>24582</folderIndex><documentName>Colorful_Floral_Shopping_Background.pdf</documentName><userDBId></userDBId><volumeId>1</volumeId><accessType>S</accessType><createdByAppName>pdf</createdByAppName><enableLog>Y</enableLog><FTSFlag>PP</FTSFlag><userName>fd.dms@mahfin.com</userName><userPassword>mfsl@123</userPassword><comment>ApplicationNo: 11234</comment><NGOAddDocDataDefCriterionBDO><dataDefIndex>762</dataDefIndex><dataDefName>MMFSL_FD_KYC_DOCUMENT</dataDefName><NGOAddDocDataDefCriteriaDataBDO>		<indexId>2971</indexId>			<indexType>S</indexType>	<indexValue>01</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>2970</indexId><indexType>S</indexType><indexValue>01</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>2969</indexId><indexType>S</indexType><indexValue>01</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>2968</indexId><indexType>S</indexType><indexValue>Aadhar</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>2967</indexId><indexType>S</indexType><indexValue>KYC</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO><indexId>2966</indexId><indexType>S</indexType><indexValue>11234</indexValue></NGOAddDocDataDefCriteriaDataBDO></NGOAddDocDataDefCriterionBDO><NGOAddDocKeywordsCriterionBDO><Keyword>Colorful_Floral_Shopping_Background.pdf</Keyword><Keyword>Address Proof</Keyword></NGOAddDocKeywordsCriterionBDO></NGOAddDocumentBDO>";
                XMLInputString =
   "<NGOAddDocumentBDO><cabinetName>" + CabinetName + "</cabinetName>" +
                   "<folderIndex>" + dMS_FD_KYC_Document_Req.CommonFields.FolderIndex + "</folderIndex>" +
                   "<documentName>" + dMS_FD_KYC_Document_Req.CommonFields.DocumentName + "</documentName>" +
                   "<userDBId></userDBId><volumeId>1</volumeId><accessType>S</accessType><createdByAppName>" + dMS_FD_KYC_Document_Req.CommonFields.FileExtension + "</createdByAppName><enableLog>Y</enableLog>" +
                "<FTSFlag>PP</FTSFlag><userName>" + Username + "</userName><userPassword>" + Password + "</userPassword>" +
                "<comment>" + dMS_FD_KYC_Document_Req.CommonFields.comment + "</comment>" +
                   "<NGOAddDocDataDefCriterionBDO><dataDefIndex>" + dMS_FD_KYC_Document_Req.CommonFields.DataDefIndex + "</dataDefIndex>" +
                   "<dataDefName>" + dMS_FD_KYC_Document_Req.CommonFields.DataDefName + "</dataDefName><NGOAddDocDataDefCriteriaDataBDO>" +
                   "<indexId>" + dMS_FD_KYC_Document_Req.Holder_Type_IndexId + "</indexId> <indexType>S</indexType><indexValue>" + dMS_FD_KYC_Document_Req.Holder_Type + "</indexValue></NGOAddDocDataDefCriteriaDataBDO>" +
                   "<NGOAddDocDataDefCriteriaDataBDO><indexId>" + dMS_FD_KYC_Document_Req.Source_SubType_IndexId + "</indexId><indexType>S</indexType>" +
                   "<indexValue>" + dMS_FD_KYC_Document_Req.Holder_Type + "</indexValue>" +
                   "</NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO>" +
                   "<indexId>" + dMS_FD_KYC_Document_Req.Source_Type_IndexId + "</indexId><indexType>S</indexType><indexValue>" + dMS_FD_KYC_Document_Req.Holder_Type + "</indexValue></NGOAddDocDataDefCriteriaDataBDO>" +
                   "<NGOAddDocDataDefCriteriaDataBDO>" +
                   "<indexId>" + dMS_FD_KYC_Document_Req.Document_Subtype_IndexId + "</indexId><indexType>S</indexType><indexValue>" + dMS_FD_KYC_Document_Req.Document_Subtype + "</indexValue></NGOAddDocDataDefCriteriaDataBDO>" +
                   "<NGOAddDocDataDefCriteriaDataBDO><indexId>" + dMS_FD_KYC_Document_Req.Document_Type_IndexId + "</indexId> <indexType>S</indexType>" +
                   "<indexValue>" + dMS_FD_KYC_Document_Req.Document_Type + "</indexValue></NGOAddDocDataDefCriteriaDataBDO><NGOAddDocDataDefCriteriaDataBDO>" +
                   "<indexId>" + dMS_FD_KYC_Document_Req.Application_Number_IndexId + "</indexId>" +
                   "<indexType>S</indexType><indexValue>" + dMS_FD_KYC_Document_Req.Application_Number + "</indexValue></NGOAddDocDataDefCriteriaDataBDO></NGOAddDocDataDefCriterionBDO>" +
                   "<NGOAddDocKeywordsCriterionBDO><Keyword>" + dMS_FD_KYC_Document_Req.CommonFields.Keyword1 + "</Keyword>" +
                   "<Keyword>" + dMS_FD_KYC_Document_Req.CommonFields.Keyword2 + "</Keyword></NGOAddDocKeywordsCriterionBDO></NGOAddDocumentBDO>";

            }
            catch (Exception)
            {

                throw;
            }
        }


        

        private string UploadFilesToServer(Uri uri, Dictionary<string, string> data, string fileName, string fileContentType, byte[] fileData)
        {
            string boundary = "----------" + DateTime.Now.Ticks.ToString("x");
            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
            httpWebRequest.ContentType = "multipart/form-data; boundary=" + boundary;
            httpWebRequest.Method = "POST";
            string responseString = string.Empty;
            using (Stream webStream = httpWebRequest.GetRequestStream())
            {
                WriteMultipartForm(webStream, boundary, data, fileName, fileContentType, fileData);

            }
            string response1 = "";
            WebResponse webResponse = httpWebRequest.GetResponse();
            using (Stream webStream = webResponse.GetResponseStream())
            {
                if (webStream != null)
                {
                    using (StreamReader responseReader = new StreamReader(webStream))
                    {

                        response1 = responseReader.ReadToEnd();
                        //Console.Out.WriteLine(response);
                    }
                }
            }
            return response1;

        }
      

        private void WriteMultipartForm(Stream s, string boundary, Dictionary<string, string> data, string fileName, string fileContentType, byte[] fileData)
        {
            try
            {
                //FileInfo fi = new FileInfo(fileName);
                //fileContentType = "image/tiff";
                string fileExtension = Path.GetExtension(fileName).Replace(".", "");
                if (fileExtension.ToUpper().Equals("PDF"))
                    fileContentType = "application/pdf";
                else
                    fileContentType = "image/" + fileExtension;

                /// The first boundary
                byte[] boundarybytes = Encoding.UTF8.GetBytes("--" + boundary + "\r\n");
                /// the last boundary.
                byte[] trailer = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");
                /// the form data, properly formatted
                string formdataTemplate = "Content-Disposition: form-data; name=\"{0}\"\r\n\r\n{1}";
                /// the form-data file upload, properly formatted
                string fileheaderTemplate = "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\";\r\nContent-Type: {2}\r\n\r\n";

                /// Added to track if we need a CRLF or not.
                bool bNeedsCRLF = false;

                if (data != null)
                {
                    foreach (string key in data.Keys)
                    {
                        /// if we need to drop a CRLF, do that.
                        if (bNeedsCRLF)
                            WriteToStream(s, "\r\n");

                        /// Write the boundary.
                        WriteToStream(s, boundarybytes);

                        /// Write the key.
                        WriteToStream(s, string.Format(formdataTemplate, key, data[key]));
                        bNeedsCRLF = true;
                    }
                }

                /// If we don't have keys, we don't need a crlf.
                if (bNeedsCRLF)
                    WriteToStream(s, "\r\n");

                WriteToStream(s, boundarybytes);
                WriteToStream(s, string.Format(fileheaderTemplate, "file", fileName, fileContentType));
                /// Write the file data to the stream.
                if (fileData != null)
                {
                    WriteToStream(s, fileData);
                }
                WriteToStream(s, trailer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void WriteToStream(Stream s, string txt)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(txt);
            s.Write(bytes, 0, bytes.Length);
        }

        private void WriteToStream(Stream s, byte[] bytes)
        {
            s.Write(bytes, 0, bytes.Length);
        }


    }
}

