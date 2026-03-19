using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FD_CORE_BROKER_CODE_REQUEST_BO
{
    public class KYCUploadBO
    {
       // public List<CKYCDocDetails> objDocBeneficary { get; set; }
      //  public List<CKYCDocDetails> objDocEntity { get; set; }
        //public List<SenoirManagement> objSenoirManagement { get; set; }
        //public LegalEntity objEntity { get; set; }
        //public List<BeneficiaryPerson> objBeneficary { get; set; }
          public string CKYCBNo { get; set; }
        public string CKYCRelTypeCount { get; set; }
        public string CKYCImageSequence { get; set; }
        public string CKYCImageType { get; set; }
        public string CKYCDocType { get; set; }
        public string CKYCDocSubType { get; set; }
        public string CKyc_ID_Number { get; set; }
        public string CKyc_ID_Expiry_Date { get; set; }
        public string CKYCImageData { get; set; }
        public string CKYCImageExtension { get; set; }
        public string CkyCFolio_No { get; set; }
        public string CKYCCategory { get; set; }
        public string CKYCDocCode { get; set; }
        public string CKYCBOFOLIONO { get; set; }
        public string CKYCDMSId { get; set; }
        public string CKYCFileName { get; set; }
        public string CKYCFilePath { get; set; }
        public string CKYCDmsURL { get; set; }
        public string CKYCISMASKED { get; set; }
        public IFormFile DocFile { get; set; }
    }

    public class CKYCDocDetails
    {
        public string CKYCBNo { get; set; }
        public string CKYCRelTypeCount { get; set; }
        public string CKYCImageSequence { get; set; }
        public string CKYCImageType { get; set; }
        public string CKYCDocType { get; set; }
        public string CKYCDocSubType { get; set; }
        public string CKyc_ID_Number { get; set; }
        public string CKyc_ID_Expiry_Date { get; set; }
        public string CKYCImageData { get; set; }
        public string CKYCImageExtension { get; set; }
        public string CkyCFolio_No { get; set; }
        public string CKYCCategory { get; set; }
        public string CKYCDocCode { get; set; }
        public string CKYCBOFOLIONO { get; set; }
        public string CKYCDMSId { get; set; }
        public string CKYCFileName { get; set; }
        public string CKYCFilePath { get; set; }
        public string CKYCDmsURL { get; set; }
        public string CKYCISMASKED { get; set; }
    }
    public class DMSRespBO
    {
        public string IntStatusCode { get; set; }
        public string status { get; set; }
        public string DocumentName { get; set; }
        public string DocNo { get; set; }
        public string Error { get; set; }
        public string msg { get; set; }
        public string dmsDocId { get; set; }
        public string dmsURL { get; set; }
    }

    public class EntityFile
    {
        public string E_FileName { get; set; }
        public string E_FilePath { get; set; }
        public string E_CKYCRelTypeCount { get; set; }
        public string E_DocType { get; set; }
        public string E_DocSubType { get; set; }
        public string E_DOC_Number { get; set; }
        public string E_DOC_Expiry_Date { get; set; }
        public string E_CKCYCategory { get; set; }
        public string E_CKCYDocCode { get; set; }
        public string E_DMSId { get; set; }
        public string E_DmsURL { get; set; }
        public string E_IsMasked { get; set; }
        public string Appl_No { get; set; }

    }

}
