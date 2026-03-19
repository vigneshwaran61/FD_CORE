using FD_CORE_BROKER_CODE_REQUEST_BO;
using FD_CORE_BROKER_MST_BO;
using FD_CORE_USER_SESSION;
using System.Data;
using System.Data.OracleClient;

namespace FD_CORE_BROKER_MST_DAL
{
    public interface IBrokerMaster
    {
       DataTable GetPaymentType(SessionBO objsession);
        DataTable GetAccountType(SessionBO objsession);
        DataTable GetADO(SessionBO objsession);
        DataTable GetBrokerStatus(SessionBO objsession);
        DataTable SelectCode(string strcode, SessionBO objsession);
        string Save_BrokerMaster(BrokerMaster_Bo brokermaster, SessionBO objsession);
        string Save_VerifyAnddedupeResult(BrokerMaster_Bo brokermaster, SessionBO sessionBO);
        string Update_BrokerMaster(BrokerMaster_Bo brokermaster, SessionBO objsession);
        DataTable CodeQuery(string strcode, SessionBO objsession);
        DataTable SelectTaxStatus(string strcode, SessionBO objsession);
        DataTable SelectBranch(string strcode, SessionBO objsession);
        DataTable SelectGroupCD(string strcode, SessionBO objsession);
        DataTable SelectBankMICR(string strcode, SessionBO objsession);
        DataTable SelectState(string strcode, SessionBO objsession);
        DataTable SelectRMCode(string strcode, SessionBO objsession);
        DataTable SelectEmpCode(string strcode, SessionBO objsession);
        string ActiveDeActiveBrokerMaster(string brokercode, string activeFlag, SessionBO sessionBO);
        string ValidatePan(string PanNo,string ItaxStatus, SessionBO objsession);
        DataTable getAddProof(SessionBO objsession);
        DataTable getIDProof(SessionBO objsession);

        #region GST Registration

        public DataSet Get_Constitution();
        public DataSet Get_PinCode_GST(string Pincode);
        public string Insert_GST_Details(GST_RegistrationBO ObjGSTRegistration, out string OUTMSg);
        public DataSet Get_Config_Details(string ConfigHdr, string ConfigType, string FormCode);

        public DataSet GetDistrict(string TalCode);
        public DataSet Get_Taluka_GST(string TalukaCode);
        public DataSet GetState(string DistCode);
        public DataSet Get_GST_Details(string BrokerCode, out string reMsg);
      
        string SaveEntityDocData(EntityFile obj, DMSRespBO objEF, SessionBO objsession);

        public string INSERT_GST(GST_RegistrationBO ObjGSTRegBO, out string OUTMSg);
        #endregion

        public int GetBrokerID(string BrokerCode,out string reMsg);


    }
}
