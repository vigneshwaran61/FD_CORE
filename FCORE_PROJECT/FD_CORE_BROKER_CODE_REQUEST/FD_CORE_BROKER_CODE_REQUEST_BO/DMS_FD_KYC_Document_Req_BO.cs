using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FD_CORE_BROKER_CODE_REQUEST_BO
{
    public class DMS_FD_KYC_Document_Req_BO
    {
        public int Holder_Type_IndexId { get; set; }
        public int Source_SubType_IndexId { get; set; }
        public int Source_Type_IndexId { get; set; }
        public int Document_Subtype_IndexId { get; set; }
        public int Document_Type_IndexId { get; set; }
        public int Application_Number_IndexId { get; set; }
        public string FileBase64 { get; set; }
        public byte[] fileBytes { get; set; }
      
        public string Holder_Type { get; set; }
        public string Source_SubType { get; set; }
        public string Source_Type { get; set; }

        public string Source { get; set; }

        public string Document_Subtype { get; set; }
        public string Document_Type { get; set; }
        public string Application_Number { get; set; }
        public string Remarks { get; set; }
        public string Img_Data_Base64 { get; set; }
        public byte[] Img_Data_Bytes { get; set; }

        public string CreatedBy { get; set; }
        public long SessionId { get; set; }
        public DMS_FD_Common_Fields CommonFields { get; set; }

    }

    public class DMS_FD_Common_Fields
    {

        public string DocumentName { get; set; }
        public int ParentFolderIndex { get; set; }
        public int FolderIndex { get; set; }
        public byte[] FilePath { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string comment { get; set; }
        public int DataDefIndex { get; set; }
        public string DataDefName { get; set; }
        public string Keyword1 { get; set; }
        public string Keyword2 { get; set; }

        public string ErrorMsg { get; set; }

        public string LineNo { get; set; }
        public string methodName { get; set; }
        public string IsFilePath_NASPath { get; set; }

    }

}
