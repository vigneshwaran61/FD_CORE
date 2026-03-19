using FD_CORE_BROKER_CODE_REQUEST_BO;
using FD_CORE_BROKER_MST_BO;
using FD_CORE_DB_HELPER;
using FD_CORE_EXCEPTION_UTILITY;
using FD_CORE_USER_SESSION;
using Microsoft.AspNetCore.Http;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Globalization;

namespace FD_CORE_BROKER_MST_DAL
{

    public class BrokerMaster_Dal : IBrokerMaster
    {
        ConnectionStringManager strmgr = new ConnectionStringManager();
        string _Connectionstring;
        public BrokerMaster_Dal()
        {
            _Connectionstring = strmgr.ConnectionString;
        }
        public DataTable GetPaymentType(SessionBO objsession)

        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                {
                    new OracleParameter("p_config_hdr_abr", OracleDbType.Varchar2, 50, "BRKMST", ParameterDirection.Input),
                        new OracleParameter("p_config_type", OracleDbType.Varchar2, 50, "PAYTYPE", ParameterDirection.Input),
                        new OracleParameter("P_FORMCODE", OracleDbType.Varchar2, 50, "FDME0040", ParameterDirection.Input),
                        new OracleParameter("P_OUT_MSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_GET_CONFIG", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable GetAccountType(SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("p_config_hdr_abr", OracleDbType.Varchar2, 50, "BRKMST", ParameterDirection.Input),
                        new OracleParameter("p_config_type", OracleDbType.Varchar2, 50, "ACCTYPE", ParameterDirection.Input),
                        new OracleParameter("P_FORMCODE", OracleDbType.Varchar2, 50, "FDME0040", ParameterDirection.Input),
                        new OracleParameter("P_OUT_MSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_GET_CONFIG", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable GetADO(SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("p_config_hdr_abr", OracleDbType.Varchar2, 50, "BRKMST", ParameterDirection.Input),
                        new OracleParameter("p_config_type", OracleDbType.Varchar2, 50, "ADO", ParameterDirection.Input),
                        new OracleParameter("P_FORMCODE", OracleDbType.Varchar2, 50, "FDME0040", ParameterDirection.Input),
                        new OracleParameter("P_OUT_MSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_GET_CONFIG", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable GetBrokerStatus(SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("p_config_hdr_abr", OracleDbType.Varchar2, 50, "BRKMST", ParameterDirection.Input),
                        new OracleParameter("p_config_type", OracleDbType.Varchar2, 50, "BRKSTATUS", ParameterDirection.Input),
                        new OracleParameter("P_FORMCODE", OracleDbType.Varchar2, 50, "FDME0040", ParameterDirection.Input),
                        new OracleParameter("P_OUT_MSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_GET_CONFIG", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable SelectCode(string strcode, SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("P_CODE", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("P_OUTMSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BROKER_DTLS_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public string Save_BrokerMaster(BrokerMaster_Bo brokermaster, SessionBO objsession)
        {
            string strBrokerCode = string.Empty;
            string strErrorCode = string.Empty;
            string strErrorMsg = string.Empty;
            try
            {
                //if (brokermaster.BrokerGroupCode != "3010" && brokermaster.BrokerCode != "")
                //{
                //    brokermaster.BrokerCode = "";
                //}
                string result=string.Empty;
                DateTime? agreementDate = string.IsNullOrEmpty(brokermaster.P_AGREEMENT_DATE) ? (DateTime?)null : DateTime.ParseExact(brokermaster.P_AGREEMENT_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture);

                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                {
                 new OracleParameter("P_BROKER_CODE", OracleDbType.Varchar2, 100, brokermaster.BrokerCode, ParameterDirection.Input),
                 new OracleParameter("P_BROKER_ID", OracleDbType.Int32, 100, brokermaster.BrokerID, ParameterDirection.Input),
                 new OracleParameter("P_GL_CODE", OracleDbType.Varchar2, 500, brokermaster.GlCode == null ? null : brokermaster.GlCode, ParameterDirection.Input),
                new OracleParameter("P_NAME", OracleDbType.Varchar2, 500, brokermaster.BrokerName, ParameterDirection.Input),
                new OracleParameter("P_TDS_CERT_NAME", OracleDbType.Varchar2, 500, brokermaster.CertName, ParameterDirection.Input),
                new OracleParameter("P_STATE_CODE", OracleDbType.Int32, 500, brokermaster.State, ParameterDirection.Input),
                new OracleParameter("P_ADD1", OracleDbType.Varchar2, 500, brokermaster.Premises, ParameterDirection.Input),
                new OracleParameter("P_ADD2", OracleDbType.Varchar2, 500, brokermaster.RoadName, ParameterDirection.Input),
                new OracleParameter("P_ADD3", OracleDbType.Varchar2, 500, brokermaster.Place, ParameterDirection.Input),
                new OracleParameter("P_BK_STATE", OracleDbType.Varchar2, 500, brokermaster.StateDescription == null ? null : brokermaster.StateDescription, ParameterDirection.Input),
                new OracleParameter("P_BK_CITY_VILLAGE", OracleDbType.Varchar2, 500, brokermaster.CityVillage, ParameterDirection.Input),
                new OracleParameter("P_BK_TALUK", OracleDbType.Varchar2, 500, brokermaster.Taluk, ParameterDirection.Input),
                new OracleParameter("P_BK_DISTRICT", OracleDbType.Varchar2, 500, brokermaster.District, ParameterDirection.Input),
                new OracleParameter("P_BK_PINCODE", OracleDbType.Varchar2, 500, brokermaster.PinCode, ParameterDirection.Input),
                new OracleParameter("P_BK_ROAD_NAME", OracleDbType.Varchar2, 500, brokermaster.RoadName, ParameterDirection.Input),
                new OracleParameter("P_BK_PLACE_LANDMARK", OracleDbType.Varchar2, 500, brokermaster.Place, ParameterDirection.Input),
                new OracleParameter("P_BR_PHONE", OracleDbType.Varchar2, 500, brokermaster.Phone, ParameterDirection.Input),
                new OracleParameter("P_BK_PREMISES", OracleDbType.Varchar2, 500, brokermaster.Premises, ParameterDirection.Input),
                new OracleParameter("P_BK_POSTBOX_NO", OracleDbType.Varchar2, 500, brokermaster.PBNo, ParameterDirection.Input),
                new OracleParameter("P_CST_REG", OracleDbType.Varchar2, 500, null, ParameterDirection.Input),
                new OracleParameter("P_ST_REG", OracleDbType.Varchar2, 500, brokermaster.ServiceTaxNo, ParameterDirection.Input),
                new OracleParameter("P_ITAX_PAN", OracleDbType.Varchar2, 500, brokermaster.PAN.ToUpper(), ParameterDirection.Input),
                new OracleParameter("P_CONTACT", OracleDbType.Varchar2, 500, brokermaster.Contact, ParameterDirection.Input),
                new OracleParameter("P_CONTACT_MOBILE_NO", OracleDbType.Varchar2, 500, brokermaster.Mobile, ParameterDirection.Input),
                new OracleParameter("P_BRANCH", OracleDbType.Varchar2, 500, brokermaster.BranchCode, ParameterDirection.Input),
                new OracleParameter("P_VIP_STAT", OracleDbType.Varchar2, 500, brokermaster.VIPStatus == null ? null : brokermaster.VIPStatus, ParameterDirection.Input),
                new OracleParameter("P_DESPATCH_MODE", OracleDbType.Varchar2, 500, brokermaster.DespMode == null ? null : brokermaster.DespMode, ParameterDirection.Input),
                new OracleParameter("P_PARTY_TAX_STAT", OracleDbType.Varchar2, 500, brokermaster.TaxStatus, ParameterDirection.Input),
                new OracleParameter("P_PARTY_PYMNT_STAT", OracleDbType.Varchar2, 500, null, ParameterDirection.Input),
                new OracleParameter("P_REC_STATUS", OracleDbType.Varchar2, 500, brokermaster.Brokerstatus == "-1" ? "A" : brokermaster.Brokerstatus, ParameterDirection.Input),
                new OracleParameter("P_USER_ID", OracleDbType.Varchar2, 500, brokermaster.EmpSAPCode == null ? null : brokermaster.EmpSAPCode, ParameterDirection.Input),
                new OracleParameter("P_BROKER_GROUP_CODE", OracleDbType.Varchar2, 500, brokermaster.BrokerGroupCode, ParameterDirection.Input),
                new OracleParameter("P_REMARK", OracleDbType.Varchar2, 500, brokermaster.Remarks, ParameterDirection.Input),
                new OracleParameter("P_JOIN_DATE", OracleDbType.Date, 500, null, ParameterDirection.Input),
                new OracleParameter("P_AMFICERT", OracleDbType.Varchar2, 500, brokermaster.AMFIInd, ParameterDirection.Input),
                new OracleParameter("P_AMFIEXTYPEID", OracleDbType.Int32, 500, null, ParameterDirection.Input),
                new OracleParameter("P_AMFIID", OracleDbType.Varchar2, 500, brokermaster.ARNNo, ParameterDirection.Input),
                new OracleParameter("P_ACCTYPEID", OracleDbType.Int32, 500, null, ParameterDirection.Input),
                new OracleParameter("P_ACCNO", OracleDbType.Varchar2, 500, brokermaster.AccountNo, ParameterDirection.Input),
                new OracleParameter("P_PAN_IND", OracleDbType.Varchar2, 500, brokermaster.PANIND == null ? null : brokermaster.PANIND, ParameterDirection.Input),
                new OracleParameter("P_BANK_MICR", OracleDbType.Varchar2, 500, brokermaster.BankMICR, ParameterDirection.Input),
                new OracleParameter("P_AC_TYPE", OracleDbType.Varchar2, 500, brokermaster.AccountType, ParameterDirection.Input),
                new OracleParameter("P_AC_NO", OracleDbType.Varchar2, 500, brokermaster.AccountNo, ParameterDirection.Input),
                new OracleParameter("P_VALID_UPTO", OracleDbType.Date, 500, brokermaster.AMFIValidUpto == "" ? null : DateTime.ParseExact(brokermaster.AMFIValidUpto, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
                new OracleParameter("P_NEFT_CODE", OracleDbType.Varchar2, 500, brokermaster.NEFT, ParameterDirection.Input),
                new OracleParameter("P_BANK_NAME", OracleDbType.Varchar2, 500, brokermaster.BankName, ParameterDirection.Input),
                new OracleParameter("P_BK_BRANCH", OracleDbType.Varchar2, 500, brokermaster.BankBranch, ParameterDirection.Input),
                new OracleParameter("P_INT_PAY_TYPE", OracleDbType.Varchar2, 500, brokermaster.PaymentType, ParameterDirection.Input),
                new OracleParameter("P_EMAIL", OracleDbType.Varchar2, 500, brokermaster.EmailID, ParameterDirection.Input),
                new OracleParameter("P_BR_DOB", OracleDbType.Date, 500, DateTime.ParseExact(brokermaster.DOBIncDt, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
                new OracleParameter("P_ADO_IND", OracleDbType.Varchar2, 500, brokermaster.ADOYesNo == "-1" ? "N" : brokermaster.ADOYesNo, ParameterDirection.Input),
                new OracleParameter("P_ADO_CODE", OracleDbType.Varchar2, 500, brokermaster.ADOCode, ParameterDirection.Input),
                new OracleParameter("P_NON_REG_BRK_GST_CALCULATE", OracleDbType.Varchar2, 500, null, ParameterDirection.Input),
                new OracleParameter("P_RM_CODE", OracleDbType.Varchar2, 500, brokermaster.RMCode, ParameterDirection.Input),
                new OracleParameter("P_EMP_CODE", OracleDbType.Varchar2, 500, brokermaster.Mobilisedby, ParameterDirection.Input),
                new OracleParameter("P_AGREEMENT_DATE", OracleDbType.Date,agreementDate, ParameterDirection.Input),
                new OracleParameter("P_AADHAR_NO", OracleDbType.Varchar2, 5000, brokermaster.AADHAR_NO, ParameterDirection.Input),
                new OracleParameter("P_KYC_ID_PROOF_CD", OracleDbType.Varchar2, 5000, brokermaster.ID_PROOF, ParameterDirection.Input),
                new OracleParameter("P_KYC_ID_PROOF_NO", OracleDbType.Varchar2, 5000, brokermaster.ID_PROOF_NO, ParameterDirection.Input),
                new OracleParameter("P_KYC_ADD_PROOF_CD", OracleDbType.Varchar2, 5000, brokermaster.ADD_PROOF, ParameterDirection.Input),
                new OracleParameter("P_KYC_ADD_PROOF_NO", OracleDbType.Varchar2, 5000, brokermaster.ADD_PROOF_NO, ParameterDirection.Input),
                new OracleParameter("P_ID_PROOF_EXP_DATE", OracleDbType.Date, 500, brokermaster.ID_PROOF_EXP_DATE == "" ? null : DateTime.ParseExact(brokermaster.ID_PROOF_EXP_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
                new OracleParameter("P_ADD_PROOF_EXP_DATE", OracleDbType.Date, 500, brokermaster.ADD_PROOF_EXP_DATE == "" ? null : DateTime.ParseExact(brokermaster.ADD_PROOF_EXP_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),

                //Added by Anjali
             new OracleParameter("P_UCIC", OracleDbType.Varchar2, 5000, brokermaster.UCIC == ""? DBNull.Value :  brokermaster.UCIC, ParameterDirection.Input),
             new OracleParameter("P_UCIC_SUBMISSION", OracleDbType.Varchar2, 5000, brokermaster.UCIC_SUBMISSION == ""? DBNull.Value :  brokermaster.UCIC_SUBMISSION, ParameterDirection.Input),
             new OracleParameter("P_GST_NO", OracleDbType.Varchar2, 5000, brokermaster.GSTNumber == ""? DBNull.Value :  brokermaster.GSTNumber, ParameterDirection.Input),
             new OracleParameter("P_KYC_DOC_STATUS", OracleDbType.Varchar2, 5000, brokermaster.KYC_DOC_STATUS == ""? DBNull.Value :  brokermaster.KYC_DOC_STATUS, ParameterDirection.Input),
             new OracleParameter("P_MAKER_ID", OracleDbType.Varchar2, 5000, brokermaster.MAKER_ID == ""? DBNull.Value :  brokermaster.MAKER_ID, ParameterDirection.Input),
             //new OracleParameter("P_MAKER_REMARKS", OracleDbType.Varchar2, 5000, brokermaster.MAKER_REMARKS == ""? DBNull.Value :  brokermaster.MAKER_REMARKS, ParameterDirection.Input),
             new OracleParameter("P_MAKER_STATUS", OracleDbType.Varchar2, 5000, brokermaster.MAKER_STATUS == ""? DBNull.Value :  brokermaster.MAKER_STATUS, ParameterDirection.Input),
             new OracleParameter("P_MAKER_ENTRY_DATE", OracleDbType.Date, 500, brokermaster.MAKER_ENTRY_DATE == "" ? null : DateTime.ParseExact(brokermaster.MAKER_ENTRY_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
             new OracleParameter("P_AUTH_ID", OracleDbType.Varchar2, 5000, brokermaster.AUTH_ID == ""? DBNull.Value :  brokermaster.AUTH_ID, ParameterDirection.Input),
             new OracleParameter("P_AUTH_REMARKS", OracleDbType.Varchar2, 5000, brokermaster.AUTH_REMARKS == ""? DBNull.Value :  brokermaster.AUTH_REMARKS, ParameterDirection.Input),
             new OracleParameter("P_AUTH_STATUS", OracleDbType.Varchar2, 5000, brokermaster.AUTH_STATUS == ""? DBNull.Value :  brokermaster.AUTH_STATUS, ParameterDirection.Input),
             new OracleParameter("P_AUTH_DATE", OracleDbType.Date, 500, brokermaster.AUTH_DATE == "" ? null : DateTime.ParseExact(brokermaster.AUTH_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
             new OracleParameter("P_STATUS", OracleDbType.Varchar2, 5000, brokermaster.STATUS == ""? DBNull.Value :  brokermaster.STATUS, ParameterDirection.Input),
             new OracleParameter("P_COMMUNICATION_MODE", OracleDbType.Varchar2, 5000, brokermaster.COMMUNICATION_MODE == ""? DBNull.Value :  brokermaster.COMMUNICATION_MODE, ParameterDirection.Input),
             new OracleParameter("P_COMMUNICATION_SENT", OracleDbType.Varchar2, 5000, brokermaster.COMMUNICATION_SENT == ""? DBNull.Value :  brokermaster.COMMUNICATION_SENT, ParameterDirection.Input),
             new OracleParameter("P_COMMUNICATION_DATE", OracleDbType.Date, 500, brokermaster.COMMUNICATION_DATE == "" ? null : DateTime.ParseExact(brokermaster.COMMUNICATION_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
             new OracleParameter("P_MSME_STATUS", OracleDbType.Varchar2, 5000, brokermaster.MSME_STATUS == ""? DBNull.Value :  brokermaster.MSME_STATUS, ParameterDirection.Input),
             new OracleParameter("P_MSME_REG_NO", OracleDbType.Varchar2, 5000, brokermaster.MSME_REG_NO == ""? DBNull.Value :  brokermaster.MSME_REG_NO, ParameterDirection.Input),

                //Added by Anjali



                new OracleParameter("P_OUT_BROKER_CODE", OracleDbType.Varchar2,5000,DBNull.Value, ParameterDirection.Output),
                new OracleParameter("P_OUT_ERROR_CODE", OracleDbType.Varchar2,5000,DBNull.Value, ParameterDirection.Output),
                new OracleParameter("P_OUT_ERROR_MSG", OracleDbType.Varchar2,5000,DBNull.Value, ParameterDirection.Output),
            };
                //int i = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BROKER_CREATION_BK", oraparam);
              //  int i = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BKCREATION_BROKREQ", oraparam);
                DataSet dt = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BKCREATION_BROKREQ", oraparam);
                strBrokerCode = Convert.ToString(oraparam[80].Value);
                strErrorCode = Convert.ToString(oraparam[81].Value);
                strErrorMsg = Convert.ToString(oraparam[82].Value);
                if (strErrorMsg != "SUCCESS")
                {
                    return strErrorMsg;
                }
                else
                {
                    return strBrokerCode;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return "Something went wrong";
                }
                else
                {
                    throw;
                }
            }
        }

        public string Save_VerifyAnddedupeResult(BrokerMaster_Bo brokermaster, SessionBO sessionBO)
        {

           
            string result = string.Empty;
            try
            {
              //  string result = string.Empty;
               // int result = 0;


                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                {
                 new OracleParameter("P_USER_ID", OracleDbType.Varchar2, 100, sessionBO.EmpCode, ParameterDirection.Input),
                 new OracleParameter("P_CREATED_IP", OracleDbType.Varchar2, 100, sessionBO.CreatedIP, ParameterDirection.Input),
                 new OracleParameter("P_SESSION_ID", OracleDbType.Int32, 100, sessionBO.Session_ID, ParameterDirection.Input),
                 new OracleParameter("P_BROKER_CODE", OracleDbType.Varchar2, 100, brokermaster.BrokerCode, ParameterDirection.Input),
                 new OracleParameter("P_PARTY_TAX_STAT", OracleDbType.Varchar2, 500, brokermaster.TaxStatus, ParameterDirection.Input),
                 new OracleParameter("P_BR_NAME", OracleDbType.Varchar2, 500, brokermaster.BrokerName, ParameterDirection.Input),
                 new OracleParameter("P_BR_DOB", OracleDbType.Date, 500, DateTime.ParseExact(brokermaster.DOBIncDt, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
                 new OracleParameter("P_BANK_ACCNO", OracleDbType.Varchar2, 500, brokermaster.AccountNo, ParameterDirection.Input),
                 new OracleParameter("P_ITAX_PAN", OracleDbType.Varchar2, 500, brokermaster.PAN.ToUpper(), ParameterDirection.Input),
                 new OracleParameter("P_BK_CITY_VILLAGE", OracleDbType.Varchar2, 500, brokermaster.CityVillage, ParameterDirection.Input),
                 new OracleParameter("P_BK_DISTRICT", OracleDbType.Varchar2, 500, brokermaster.District, ParameterDirection.Input),
                 new OracleParameter("P_BK_EMAIL", OracleDbType.Varchar2, 500, brokermaster.EmailID, ParameterDirection.Input),
                 new OracleParameter("P_BK_PLACE_LANDMARK", OracleDbType.Varchar2, 500, brokermaster.Place, ParameterDirection.Input),
                 new OracleParameter("P_BK_MOBILE_NO", OracleDbType.Varchar2, 500, brokermaster.Mobile, ParameterDirection.Input),
                 new OracleParameter("P_BK_PHONE", OracleDbType.Varchar2, 500, brokermaster.Phone, ParameterDirection.Input),
                 new OracleParameter("P_BK_PINCODE", OracleDbType.Varchar2, 500, brokermaster.PinCode, ParameterDirection.Input),
                 new OracleParameter("P_BK_PREMISES", OracleDbType.Varchar2, 500, brokermaster.Premises, ParameterDirection.Input),
                 new OracleParameter("P_BK_ROAD_NAME", OracleDbType.Varchar2, 500, brokermaster.RoadName, ParameterDirection.Input),
                 //new OracleParameter("P_BK_STATE", OracleDbType.Varchar2, 500, brokermaster.StateDescription == null ? null : brokermaster.StateDescription, ParameterDirection.Input),
                 new OracleParameter("P_BK_STATE", OracleDbType.Varchar2, 500, brokermaster.State , ParameterDirection.Input),
                 new OracleParameter("P_BK_TALUK", OracleDbType.Varchar2, 500, brokermaster.Taluk, ParameterDirection.Input),
                new OracleParameter("P_AADHAR_NO", OracleDbType.Varchar2, 500, "", ParameterDirection.Input),
                new OracleParameter("P_DRIVING_LICENSE", OracleDbType.Varchar2, 500, "", ParameterDirection.Input),
                new OracleParameter("P_PASSPORT", OracleDbType.Varchar2, 500, "", ParameterDirection.Input),
                new OracleParameter("P_VOTER_ID", OracleDbType.Varchar2, 500, "", ParameterDirection.Input),
                new OracleParameter("P_RATION_CARD", OracleDbType.Varchar2, 500,"", ParameterDirection.Input),
                new OracleParameter("P_OUT_MSG", OracleDbType.Varchar2, 5000, DBNull.Value, ParameterDirection.Output),
                new OracleParameter("P_URL", OracleDbType.Varchar2, 5000, DBNull.Value, ParameterDirection.Output)

                
                };
                int i = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FINDCUST_DEDUPE_NEW_BK", oraparam);
                result = Convert.ToString(oraparam[26].Value);
                return result;
                
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, sessionBO);
                    return "Something went wrong";
                }
                else
                {
                    throw;
                }
            }
        }

       
        public string Update_BrokerMaster(BrokerMaster_Bo brokermaster, SessionBO objsession)
        {
            string result = string.Empty;
            try
            {
                //string result = string.Empty;
                DateTime? agreementDate = string.IsNullOrEmpty(brokermaster.P_AGREEMENT_DATE) ? (DateTime?)null : DateTime.ParseExact(brokermaster.P_AGREEMENT_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                if (agreementDate == null)
                {
                    agreementDate = DateTime.Now;
                }

                OracleParameter[] oraparam = new OracleParameter[]
                {
                    new OracleParameter("P_BROKER_CD", OracleDbType.Varchar2, 500, brokermaster.BrokerCode, ParameterDirection.Input),
                    new OracleParameter("P_GL_CODE", OracleDbType.Varchar2, 500, brokermaster.GlCode == null ? null : brokermaster.GlCode, ParameterDirection.Input),
                    new OracleParameter("P_SUB_CODE", OracleDbType.Varchar2, 500, brokermaster.BrokerCode, ParameterDirection.Input),
                    new OracleParameter("P_NAME", OracleDbType.Varchar2, 500, brokermaster.BrokerName, ParameterDirection.Input),
                    new OracleParameter("P_TDS_CERT_NAME", OracleDbType.Varchar2, 500, brokermaster.CertName, ParameterDirection.Input),
                    new OracleParameter("P_STATE_CODE", OracleDbType.Int32, 500, brokermaster.State, ParameterDirection.Input),
                    new OracleParameter("P_ADD1", OracleDbType.Varchar2, 500, brokermaster.Premises, ParameterDirection.Input),
                    new OracleParameter("P_ADD2", OracleDbType.Varchar2, 500, brokermaster.RoadName, ParameterDirection.Input),
                    new OracleParameter("P_ADD3", OracleDbType.Varchar2, 500, brokermaster.Place, ParameterDirection.Input),
                    new OracleParameter("P_BK_STATE", OracleDbType.Varchar2, 500, brokermaster.StateDescription == null ? null : brokermaster.StateDescription, ParameterDirection.Input),
                    new OracleParameter("P_BK_CITY_VILLAGE", OracleDbType.Varchar2, 500, brokermaster.CityVillage, ParameterDirection.Input),
                    new OracleParameter("P_BK_TALUK", OracleDbType.Varchar2, 500, brokermaster.Taluk, ParameterDirection.Input),
                    new OracleParameter("P_BK_DISTRICT", OracleDbType.Varchar2, 500, brokermaster.District, ParameterDirection.Input),
                    new OracleParameter("P_BK_PINCODE", OracleDbType.Varchar2, 500, brokermaster.PinCode, ParameterDirection.Input),
                    new OracleParameter("P_BK_ROAD_NAME", OracleDbType.Varchar2, 500, brokermaster.RoadName, ParameterDirection.Input),
                    new OracleParameter("P_BK_PLACE_LANDMARK", OracleDbType.Varchar2, 500, brokermaster.Place, ParameterDirection.Input),
                    new OracleParameter("P_BR_PHONE", OracleDbType.Varchar2, 500, brokermaster.Phone, ParameterDirection.Input),
                    new OracleParameter("P_BK_PREMISES", OracleDbType.Varchar2, 500, brokermaster.Premises, ParameterDirection.Input),
                    new OracleParameter("P_BK_POSTBOX_NO", OracleDbType.Varchar2, 500, brokermaster.PBNo, ParameterDirection.Input),
                    new OracleParameter("P_CST_REG", OracleDbType.Varchar2, 500, null, ParameterDirection.Input),
                    new OracleParameter("P_ST_REG", OracleDbType.Varchar2, 500, brokermaster.ServiceTaxNo, ParameterDirection.Input),
                    new OracleParameter("P_ITAX_PAN", OracleDbType.Varchar2, 500, brokermaster.PAN.ToUpper(), ParameterDirection.Input),
                    new OracleParameter("P_CONTACT", OracleDbType.Varchar2, 500, brokermaster.Contact, ParameterDirection.Input),
                    new OracleParameter("P_CONTACT_MOBILE_NO", OracleDbType.Varchar2, 500, brokermaster.Mobile, ParameterDirection.Input),
                    new OracleParameter("P_BRANCH", OracleDbType.Varchar2, 500, brokermaster.BranchCode, ParameterDirection.Input),
                    new OracleParameter("P_VIP_STAT", OracleDbType.Varchar2, 500, brokermaster.VIPStatus == null ? null : brokermaster.VIPStatus, ParameterDirection.Input),
                    new OracleParameter("P_DESPATCH_MODE", OracleDbType.Varchar2, 500, brokermaster.DespMode == null ? null : brokermaster.DespMode, ParameterDirection.Input),
                    new OracleParameter("P_PARTY_TAX_STAT", OracleDbType.Varchar2, 500, brokermaster.TaxStatus, ParameterDirection.Input),
                    new OracleParameter("P_PARTY_PYMNT_STAT", OracleDbType.Varchar2, 500, null, ParameterDirection.Input),
                    new OracleParameter("P_REC_STATUS", OracleDbType.Varchar2, 500, brokermaster.Brokerstatus, ParameterDirection.Input),
                    new OracleParameter("P_USER_ID", OracleDbType.Varchar2, 500, brokermaster.EmpSAPCode == null ? null : brokermaster.EmpSAPCode, ParameterDirection.Input),
                    new OracleParameter("P_BROKER_GROUP_CODE", OracleDbType.Varchar2, 500, brokermaster.BrokerGroupCode, ParameterDirection.Input),
                    new OracleParameter("P_REMARK", OracleDbType.Varchar2, 500, brokermaster.Remarks, ParameterDirection.Input),
                    new OracleParameter("P_JOIN_DATE", OracleDbType.Date, 500, null, ParameterDirection.Input),
                    new OracleParameter("P_AMFICERT", OracleDbType.Varchar2, 500, brokermaster.AMFIInd, ParameterDirection.Input),
                    new OracleParameter("P_AMFIEXTYPEID", OracleDbType.Int32, 500, null, ParameterDirection.Input),
                    new OracleParameter("P_AMFIID", OracleDbType.Varchar2, 500, brokermaster.ARNNo, ParameterDirection.Input),
                    new OracleParameter("P_ACCTYPEID", OracleDbType.Int32, 500, null, ParameterDirection.Input),
                    new OracleParameter("P_ACCNO", OracleDbType.Varchar2, 500, brokermaster.AccountNo, ParameterDirection.Input),
                    new OracleParameter("P_PAN_IND", OracleDbType.Varchar2, 500, brokermaster.PANIND == null ? null : brokermaster.PANIND, ParameterDirection.Input),
                    new OracleParameter("P_BANK_MICR", OracleDbType.Varchar2, 500, brokermaster.BankMICR, ParameterDirection.Input),
                    new OracleParameter("P_AC_TYPE", OracleDbType.Varchar2, 500, brokermaster.AccountType, ParameterDirection.Input),
                    new OracleParameter("P_AC_NO", OracleDbType.Varchar2, 500, brokermaster.AccountNo, ParameterDirection.Input),
                    new OracleParameter("P_VALID_UPTO", OracleDbType.Date, 500, brokermaster.AMFIValidUpto == "" ? null : DateTime.ParseExact(brokermaster.AMFIValidUpto, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
                    new OracleParameter("P_NEFT_CODE", OracleDbType.Varchar2, 500, brokermaster.NEFT, ParameterDirection.Input),
                    new OracleParameter("P_BANK_NAME", OracleDbType.Varchar2, 500, brokermaster.BankName, ParameterDirection.Input),
                    new OracleParameter("P_BK_BRANCH", OracleDbType.Varchar2, 500, brokermaster.BankBranch, ParameterDirection.Input),
                    new OracleParameter("P_INT_PAY_TYPE", OracleDbType.Varchar2, 500, brokermaster.PaymentType, ParameterDirection.Input),
                    new OracleParameter("P_EMAIL", OracleDbType.Varchar2, 500, brokermaster.EmailID, ParameterDirection.Input),
                    new OracleParameter("P_BR_DOB", OracleDbType.Date, 500, DateTime.ParseExact(brokermaster.DOBIncDt, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
                    new OracleParameter("P_ADO_IND", OracleDbType.Varchar2, 500, brokermaster.ADOYesNo == "-1" ? "N" :brokermaster.ADOYesNo, ParameterDirection.Input),
                    new OracleParameter("P_ADO_CODE", OracleDbType.Varchar2, 500, brokermaster.ADOCode, ParameterDirection.Input),
                    new OracleParameter("P_NON_REG_BRK_GST_CALCULATE", OracleDbType.Varchar2, 500, null, ParameterDirection.Input),
                    new OracleParameter("P_RM_CODE", OracleDbType.Varchar2, 500, brokermaster.RMCode, ParameterDirection.Input),
                    new OracleParameter("P_EMP_CODE", OracleDbType.Varchar2, 500, brokermaster.Mobilisedby, ParameterDirection.Input),
                    new OracleParameter("P_AGREEMENT_DATE", OracleDbType.Date, 500,agreementDate, ParameterDirection.Input),
                    new OracleParameter("P_AADHAR_NO", OracleDbType.Varchar2, 500, brokermaster.AADHAR_NO, ParameterDirection.Input),
                    new OracleParameter("P_KYC_ID_PROOF_CD", OracleDbType.Varchar2, 500, brokermaster.ID_PROOF, ParameterDirection.Input),
                    new OracleParameter("P_KYC_ID_PROOF_NO", OracleDbType.Varchar2, 500, brokermaster.ID_PROOF_NO, ParameterDirection.Input),
                    new OracleParameter("P_KYC_ADD_PROOF_CD", OracleDbType.Varchar2, 500, brokermaster.ADD_PROOF, ParameterDirection.Input),
                    new OracleParameter("P_KYC_ADD_PROOF_NO", OracleDbType.Varchar2, 500, brokermaster.ADD_PROOF_NO, ParameterDirection.Input),
                    new OracleParameter("P_ID_PROOF_EXP_DATE", OracleDbType.Date, 500, brokermaster.ID_PROOF_EXP_DATE == "" ? null : DateTime.ParseExact(brokermaster.ID_PROOF_EXP_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
                    new OracleParameter("P_ADD_PROOF_EXP_DATE", OracleDbType.Date, 500, brokermaster.ADD_PROOF_EXP_DATE == "" ? null : DateTime.ParseExact(brokermaster.ADD_PROOF_EXP_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),
                    new OracleParameter("P_OUT_ERROR_MSG", OracleDbType.Varchar2, 5000, DBNull.Value, ParameterDirection.Output),
                   
                   // DateTime.ParseExact(brokermaster.P_AGREEMENT_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture), ParameterDirection.Input),

            };
                int i = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BROKER_DTLS_UPD_BK", oraparam);
                result = Convert.ToString(oraparam[63].Value);
                return result;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return "Something went wrong";
                }
                else
                {
                    throw;
                }
            }
        }

        public string ActiveDeActiveBrokerMaster(String brokerCode, string LV_ACTIVE, SessionBO objsession)
        {
            string result = string.Empty;
            try
            {
                OracleParameter[] oraparam = new OracleParameter[]
                {
                    new OracleParameter("P_USER_ID", OracleDbType.Varchar2, 500, objsession.EmpCode, ParameterDirection.Input),
                    new OracleParameter("P_BROKER_CD", OracleDbType.Varchar2, 500, brokerCode, ParameterDirection.Input),
                    new OracleParameter("LV_ACTIVE ", OracleDbType.Char, 1, LV_ACTIVE, ParameterDirection.Input),
                    new OracleParameter("P_OUTMSG", OracleDbType.Varchar2, 5000, DBNull.Value, ParameterDirection.Output)
                };
                int i = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BROKER_DEACTIVE_BK", oraparam);
                result = Convert.ToString(oraparam[3].Value);
                return result;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return "Something went wrong";
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable CodeQuery(string strcode, SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("p_broker_cd", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("p_out_msg", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BROKER_DTLS_VW_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable SelectTaxStatus(string strcode, SessionBO objsession)
        {
            try
            {
                DataTable dt = new DataTable();
                using (OracleConnection objConn = new OracleConnection(_Connectionstring))
                {
                    DataSet ds = new DataSet();
                    OracleParameter[] oraparam = new OracleParameter[]
                        {
                        new OracleParameter("P_DESC", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("P_OUTMSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                    };
                    ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_IT_STAT_BK", oraparam);
                    return ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public DataTable SelectBranch(string strcode, SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("P_DESC", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("P_OUTMSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BRANCH_MSTR_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable SelectGroupCD(string strcode, SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("P_DESC", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("P_OUTMSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BROKER_GRP_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public DataTable SelectBankMICR(string strcode, SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("P_DESC", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("P_OUTMSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_BANK_MICR_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable SelectState(string strcode, SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("P_DESC", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("P_OUTMSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_STATE_MSTR_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable SelectRMCode(string strcode, SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                {
                        new OracleParameter("P_DESC", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("P_OUTMSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_EMP_MSTR_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }
        public DataTable SelectEmpCode(string strcode, SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                        new OracleParameter("P_DESC", OracleDbType.Varchar2, 50, strcode == null ? DBNull.Value : strcode.ToUpper(), ParameterDirection.Input),
                        new OracleParameter("P_OUTMSG", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_DSP_EMP_ALL_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }

        public DataTable getAddProof(SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {
                  
                        new OracleParameter("P_PROOF_DTLS", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_KYCADDPRF_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }


        public DataTable getIDProof(SessionBO objsession)
        {
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                    {

                        new OracleParameter("P_PROOF_DTLS", OracleDbType.RefCursor, 400, ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_KYCIDPRF_BK", oraparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }


        public string ValidatePan(string PanNo,string ItaxStatus, SessionBO objsession)
        {
            string Outputmsg = string.Empty;
            try
            {
                
                DataSet ds = new DataSet();
                OracleParameter[] oraparam = new OracleParameter[]
                {
                     new OracleParameter("result", OracleDbType.Varchar2, 400,ItaxStatus, ParameterDirection.ReturnValue),
                     new OracleParameter("P_ITAX_PAN", OracleDbType.Varchar2, 50, PanNo.ToUpper(), ParameterDirection.Input),
                     new OracleParameter("P_PARTY_TAX_STAT", OracleDbType.Varchar2, 50, DBNull.Value, ParameterDirection.Input),

                };
                int i = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "FN_FDCORE_PANVLD_BK", oraparam);
                return Outputmsg = Convert.ToString(oraparam[0].Value);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("ORA"))
                {
                    ExceptionUtility.ClientSideErrorLog(ex.Message, _Connectionstring, objsession);
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }



        #region GST Registration
        public DataSet Get_Constitution()
        {
            DataSet ds = new DataSet();
            try
            {
                OracleParameter[] param = new OracleParameter[]
                {
                    new OracleParameter("P_GSTCONSTITUTION",OracleDbType.RefCursor,ParameterDirection.Output),
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_CONSTITUTION_BROKREQ", param);
            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetDistrict(string TalCode)
        {
            DataSet ds = new DataSet();
            try
            {
                OracleParameter[] param = new OracleParameter[]
                {
                     new OracleParameter("P_DISTRICT", OracleDbType.Varchar2, 50, TalCode, ParameterDirection.Input),
                    new OracleParameter("P_GEO_DISTRICT",OracleDbType.RefCursor,ParameterDirection.Output),
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_DISTRICT_BROKREQ", param);
            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }


        public DataSet GetState(string DistCode)
        {
            DataSet ds = new DataSet();
            try
            {
                OracleParameter[] param = new OracleParameter[]
                {
                     new OracleParameter("P_STATE", OracleDbType.Varchar2, 50, DistCode, ParameterDirection.Input),
                    new OracleParameter("P_GEO_GEO_STATE",OracleDbType.RefCursor,ParameterDirection.Output),
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_STATE_BROKREQ", param);
            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }

        public DataSet Get_PinCode_GST(string PinCode)
        {
            DataSet ds = new DataSet();
            try
            {
                OracleParameter[] param = new OracleParameter[]
                {
                     new OracleParameter("P_PIN_CODE", OracleDbType.Varchar2, 50, PinCode, ParameterDirection.Input),
                    new OracleParameter("P_GEO_PIN",OracleDbType.RefCursor,ParameterDirection.Output),
                    new OracleParameter("P_GEO_GEO_TALUK",OracleDbType.RefCursor,ParameterDirection.Output),
                    new OracleParameter("P_GEO_DISTRICT",OracleDbType.RefCursor,ParameterDirection.Output),
                    new OracleParameter("P_GEO_GEO_STATE",OracleDbType.RefCursor,ParameterDirection.Output),
                    new OracleParameter("P_TALUKA", OracleDbType.Varchar2, 50, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_DISTRICT", OracleDbType.Varchar2, 50, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_STATE", OracleDbType.Varchar2, 50, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_OUTMSG",OracleDbType.Varchar2,ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_PINCODE_BROKREQ", param);
            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }



        //public DataSet Get_PinCode_GST(string PinCode)
        //{
        //    DataSet ds = new DataSet();
        //    try
        //    {
        //        OracleParameter[] param = new OracleParameter[]
        //        {
        //             new OracleParameter("P_PIN_NO", OracleDbType.Varchar2,50,PinCode,ParameterDirection.Input),
        //      new OracleParameter("P_OUTMSG", OracleDbType.Varchar2,"",ParameterDirection.Output),
        //      new OracleParameter("P_DISTRICT_MST", OracleDbType.RefCursor,"",ParameterDirection.Output)
        //        };
        //        ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_DEPMSTR_GET_DIST", param);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}
        //public DataSet Get_PinCode_GST(string PinCode)
        //{
        //    DataSet ds = new DataSet();
        //    try
        //    {
        //        OracleParameter[] param = new OracleParameter[]
        //        {
        //             new OracleParameter("P_PIN_NO", OracleDbType.Varchar2,50,PinCode,ParameterDirection.Input),
        //      new OracleParameter("P_OUTMSG", OracleDbType.Varchar2,"",ParameterDirection.Output),
        //      new OracleParameter("P_DISTRICT_MST", OracleDbType.RefCursor,"",ParameterDirection.Output)
        //        };
        //        ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_PINCODE_GST", param);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}


        public DataSet Get_Taluka_GST(string Taluka)
        {
            DataSet ds = new DataSet();
            try
            {
                OracleParameter[] param = new OracleParameter[]
                {
                     new OracleParameter("P_TALUKA", OracleDbType.Varchar2, 50, Taluka, ParameterDirection.Input),
                    new OracleParameter("P_GEO_GEO_TALUK",OracleDbType.RefCursor,ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_TALUKA_BROKREQ", param);
            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }

        public DataSet Get_Config_Details(string ConfigHdr, string ConfigType, string FormCode)
        {
            DataSet ds = new DataSet();
            try
            {
                OracleParameter[] param = new OracleParameter[]
                {
                     new OracleParameter("P_CONFIG_HDR_ABR", OracleDbType.Varchar2, 50, ConfigHdr, ParameterDirection.Input),
                     new OracleParameter("P_CONFIG_TYPE", OracleDbType.Varchar2, 50, ConfigType, ParameterDirection.Input),
                     new OracleParameter("P_FORMCODE", OracleDbType.Varchar2, 50, FormCode, ParameterDirection.Input),
                    new OracleParameter("P_OUT_MSG",OracleDbType.RefCursor,ParameterDirection.Output)
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_GET_CONFIG", param);
            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }




        public string Insert_GST_Details(GST_RegistrationBO ObjGSTRegBO,out string OUTMSg)
        {
            DataSet ds = new DataSet();
            int result;
            string strBrokerCode = string.Empty;
            string StateCode = string.Empty;
            try
            {
                
                OracleParameter[] parameterArray = new OracleParameter[]
              {
                new OracleParameter("P_ENTITY_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_ENTITY_CODE == ""? DBNull.Value : ObjGSTRegBO.P_ENTITY_CODE, ParameterDirection.Input),
                new OracleParameter("P_SUPPLIER_NAME", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_SUPPLIER_NAME == ""? DBNull.Value : ObjGSTRegBO.P_SUPPLIER_NAME, ParameterDirection.Input),
                 new OracleParameter("P_LOCATION_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_LOCATION_CODE == ""? DBNull.Value : ObjGSTRegBO.P_LOCATION_CODE, ParameterDirection.Input),

                new OracleParameter("P_LOCATION_NAME", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_LOCATION_NAME == ""? DBNull.Value : ObjGSTRegBO.P_LOCATION_NAME, ParameterDirection.Input),
                new OracleParameter("P_PAN", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_PAN == ""? DBNull.Value : ObjGSTRegBO.P_PAN, ParameterDirection.Input),
                new OracleParameter("P_CONSTITUTION", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_CONSTITUTION == ""? DBNull.Value : ObjGSTRegBO.P_CONSTITUTION, ParameterDirection.Input),
                new OracleParameter("P_PRIMARY_CONTACT_PERSON", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_PRIMARY_CONTACT_PERSON == ""? DBNull.Value : ObjGSTRegBO.P_PRIMARY_CONTACT_PERSON, ParameterDirection.Input),
                new OracleParameter("P_PREMISES", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_PREMISES == ""? DBNull.Value : ObjGSTRegBO.P_PREMISES, ParameterDirection.Input),
                new OracleParameter("P_ROAD_NAME", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_ROAD_NAME == ""? DBNull.Value : ObjGSTRegBO.P_ROAD_NAME, ParameterDirection.Input),
                new OracleParameter("P_LOCATION_VILLAGE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_LOCATION_VILLAGE == ""? DBNull.Value : ObjGSTRegBO.P_LOCATION_VILLAGE, ParameterDirection.Input),
                new OracleParameter("P_TALUK", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_TALUK == ""? DBNull.Value : ObjGSTRegBO.P_TALUK, ParameterDirection.Input),
                new OracleParameter("P_TALUK_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_TALUK_CODE == ""? DBNull.Value : ObjGSTRegBO.P_TALUK_CODE, ParameterDirection.Input),
                new OracleParameter("P_DISTRICT", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_DISTRICT == ""? DBNull.Value : ObjGSTRegBO.P_DISTRICT, ParameterDirection.Input),
                new OracleParameter("P_DISTRICT_CODE", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_DISTRICT_CODE == ""? DBNull.Value : ObjGSTRegBO.P_DISTRICT_CODE, ParameterDirection.Input),
                new OracleParameter("P_STATE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_STATE == ""? DBNull.Value : ObjGSTRegBO.P_STATE, ParameterDirection.Input),
                new OracleParameter("P_PINCODE", OracleDbType.Int32, 500, ObjGSTRegBO.P_PINCODE == ""? DBNull.Value : ObjGSTRegBO.P_PINCODE, ParameterDirection.Input),
                new OracleParameter("P_PHONE_NO", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_PHONE_NO == ""? DBNull.Value : ObjGSTRegBO.P_PHONE_NO, ParameterDirection.Input),
                new OracleParameter("P_MOBILE_NO", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_MOBILE_NO == ""? DBNull.Value : ObjGSTRegBO.P_MOBILE_NO, ParameterDirection.Input),
                new OracleParameter("P_EMAIL_ID", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_EMAIL_ID == ""? DBNull.Value : ObjGSTRegBO.P_EMAIL_ID, ParameterDirection.Input),
                new OracleParameter("P_HSN_CODE_SAC", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_HSN_CODE_SAC == ""? DBNull.Value : ObjGSTRegBO.P_HSN_CODE_SAC, ParameterDirection.Input),
                new OracleParameter("P_SERVICE_CATEGORY", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_SERVICE_CATEGORY == ""? DBNull.Value : ObjGSTRegBO.P_SERVICE_CATEGORY, ParameterDirection.Input),
                new OracleParameter("P_GSTPAYABLEON", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GSTPAYABLEON == ""? DBNull.Value : ObjGSTRegBO.P_GSTPAYABLEON, ParameterDirection.Input),
                new OracleParameter("P_DATA_SOURCE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_DATA_SOURCE == ""? DBNull.Value : ObjGSTRegBO.P_DATA_SOURCE, ParameterDirection.Input),
                new OracleParameter("P_DB_SOURCE", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_DB_SOURCE == ""? DBNull.Value : ObjGSTRegBO.P_DB_SOURCE, ParameterDirection.Input),
                new OracleParameter("P_ENTITY_STATE_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_ENTITY_STATE_CODE == ""? DBNull.Value : ObjGSTRegBO.P_ENTITY_STATE_CODE, ParameterDirection.Input),
                new OracleParameter("P_LONGITUDE", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_LONGITUDE == ""? DBNull.Value : ObjGSTRegBO.P_LONGITUDE, ParameterDirection.Input),
                new OracleParameter("P_LATITUDE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_LATITUDE == ""? DBNull.Value : ObjGSTRegBO.P_LATITUDE, ParameterDirection.Input),
                new OracleParameter("P_CONTRACT_NO", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_CONTRACT_NO == ""? DBNull.Value : ObjGSTRegBO.P_CONTRACT_NO, ParameterDirection.Input),
                new OracleParameter("P_AADHAR_NO", OracleDbType.Int32, 500, ObjGSTRegBO.P_AADHAR_NO == ""? DBNull.Value : ObjGSTRegBO.P_AADHAR_NO, ParameterDirection.Input),
                new OracleParameter("P_GST_STATE_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GST_STATE_CODE == ""? DBNull.Value : ObjGSTRegBO.P_GST_STATE_CODE, ParameterDirection.Input),
                new OracleParameter("P_ENTRY_SOURCE", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_ENTRY_SOURCE == ""? DBNull.Value : ObjGSTRegBO.P_ENTRY_SOURCE, ParameterDirection.Input),
                new OracleParameter("P_USER_ID", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_USER_ID == ""? DBNull.Value : ObjGSTRegBO.P_USER_ID, ParameterDirection.Input),
                new OracleParameter("P_IP_ADDRESS", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_IP_ADDRESS == ""? DBNull.Value : ObjGSTRegBO.P_IP_ADDRESS, ParameterDirection.Input),
                new OracleParameter("P_TFR_FLAG", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_TFR_FLAG == ""? DBNull.Value : ObjGSTRegBO.P_TFR_FLAG, ParameterDirection.Input),
                new OracleParameter("P_TFR_DATE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_TFR_DATE == ""? DBNull.Value : ObjGSTRegBO.P_TFR_DATE, ParameterDirection.Input),
                new OracleParameter("P_GST_DECLARATION", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GST_DECLARATION == ""? DBNull.Value : ObjGSTRegBO.P_GST_DECLARATION, ParameterDirection.Input),
                new OracleParameter("P_GSTIN_UIN", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GSTIN_UIN == ""? DBNull.Value : ObjGSTRegBO.P_GSTIN_UIN, ParameterDirection.Input),
                     new OracleParameter("P_OUTMSG", OracleDbType.Varchar2,500,DBNull.Value, ParameterDirection.Output)
              };
                 ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_GSTENTRY_GST", parameterArray);
                strBrokerCode = Convert.ToString(parameterArray[36].Value) +"" + Convert.ToString(parameterArray[34].Value);
                OUTMSg = Convert.ToString(parameterArray[37].Value);
                //strErrorCode = Convert.ToString(oraparam[81].Value);
                //strErrorMsg = Convert.ToString(oraparam[82].Value);
            }
            catch (Exception ex)
            {
                throw;
            }
            return strBrokerCode;
        }

        public string INSERT_GST(GST_RegistrationBO ObjGSTRegBO, out string OUTMSg)
        {
            DataSet ds = new DataSet();
            int result;
            string strBrokerCode = string.Empty;
            string StateCode = string.Empty;
            try
            {

                OracleParameter[] parameterArray = new OracleParameter[]
              {
                new OracleParameter("P_BROKER_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_ENTITY_CODE == ""? DBNull.Value : ObjGSTRegBO.P_ENTITY_CODE, ParameterDirection.Input),
                new OracleParameter("P_NAME", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_SUPPLIER_NAME == ""? DBNull.Value : ObjGSTRegBO.P_SUPPLIER_NAME, ParameterDirection.Input),
                 new OracleParameter("P_LOCATION_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_LOCATION_CODE == ""? DBNull.Value : ObjGSTRegBO.P_LOCATION_CODE, ParameterDirection.Input),

                new OracleParameter("P_LOCATION_NAME", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_LOCATION_NAME == ""? DBNull.Value : ObjGSTRegBO.P_LOCATION_NAME, ParameterDirection.Input),
                new OracleParameter("P_ITAX_PAN", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_PAN == ""? DBNull.Value : ObjGSTRegBO.P_PAN, ParameterDirection.Input),
                new OracleParameter("P_CONSTITUTION", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_CONSTITUTION == ""? DBNull.Value : ObjGSTRegBO.P_CONSTITUTION, ParameterDirection.Input),
                new OracleParameter("P_PRIMARY_CONTACT_PERSON", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_PRIMARY_CONTACT_PERSON == ""? DBNull.Value : ObjGSTRegBO.P_PRIMARY_CONTACT_PERSON, ParameterDirection.Input),
                new OracleParameter("P_BK_PREMISES", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_PREMISES == ""? DBNull.Value : ObjGSTRegBO.P_PREMISES, ParameterDirection.Input),
                new OracleParameter("P_BK_ROAD_NAME", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_ROAD_NAME == ""? DBNull.Value : ObjGSTRegBO.P_ROAD_NAME, ParameterDirection.Input),
                new OracleParameter("P_BK_CITY_VILLAGE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_LOCATION_VILLAGE == ""? DBNull.Value : ObjGSTRegBO.P_LOCATION_VILLAGE, ParameterDirection.Input),
                new OracleParameter("P_BK_TALUK", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_TALUK == ""? DBNull.Value : ObjGSTRegBO.P_TALUK, ParameterDirection.Input),
                new OracleParameter("P_BK_TALUK_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_TALUK_CODE == ""? DBNull.Value : ObjGSTRegBO.P_TALUK_CODE, ParameterDirection.Input),
                new OracleParameter("P_BK_DISTRICT", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_DISTRICT == ""? DBNull.Value : ObjGSTRegBO.P_DISTRICT, ParameterDirection.Input),
                new OracleParameter("P_BK_DISTRICT_CODE", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_DISTRICT_CODE == ""? DBNull.Value : ObjGSTRegBO.P_DISTRICT_CODE, ParameterDirection.Input),
                new OracleParameter("P_BK_STATE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_STATE == ""? DBNull.Value : ObjGSTRegBO.P_STATE, ParameterDirection.Input),
                new OracleParameter("P_BK_PINCODE", OracleDbType.Int32, 500, ObjGSTRegBO.P_PINCODE == ""? DBNull.Value : ObjGSTRegBO.P_PINCODE, ParameterDirection.Input),
                new OracleParameter("P_BR_PHONE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_PHONE_NO == ""? DBNull.Value : ObjGSTRegBO.P_PHONE_NO, ParameterDirection.Input),
                new OracleParameter("P_CONTACT_MOBILE_NO", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_MOBILE_NO == ""? DBNull.Value : ObjGSTRegBO.P_MOBILE_NO, ParameterDirection.Input),
                new OracleParameter("P_EMAIL", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_EMAIL_ID == ""? DBNull.Value : ObjGSTRegBO.P_EMAIL_ID, ParameterDirection.Input),
                new OracleParameter("P_HSN_CODE_SAC", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_HSN_CODE_SAC == ""? DBNull.Value : ObjGSTRegBO.P_HSN_CODE_SAC, ParameterDirection.Input),
                new OracleParameter("P_SERVICE_CATEGORY", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_SERVICE_CATEGORY == ""? DBNull.Value : ObjGSTRegBO.P_SERVICE_CATEGORY, ParameterDirection.Input),
                new OracleParameter("P_GSTPAYABLEON", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GSTPAYABLEON == ""? DBNull.Value : ObjGSTRegBO.P_GSTPAYABLEON, ParameterDirection.Input),
                new OracleParameter("P_DATA_SOURCE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_DATA_SOURCE == ""? DBNull.Value : ObjGSTRegBO.P_DATA_SOURCE, ParameterDirection.Input),
                new OracleParameter("P_DB_SOURCE", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_DB_SOURCE == ""? DBNull.Value : ObjGSTRegBO.P_DB_SOURCE, ParameterDirection.Input),
                new OracleParameter("P_ENTITY_STATE_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_ENTITY_STATE_CODE == ""? DBNull.Value : ObjGSTRegBO.P_ENTITY_STATE_CODE, ParameterDirection.Input),
                new OracleParameter("P_LONGITUDE", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_LONGITUDE == ""? DBNull.Value : ObjGSTRegBO.P_LONGITUDE, ParameterDirection.Input),
                new OracleParameter("P_LATITUDE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_LATITUDE == ""? DBNull.Value : ObjGSTRegBO.P_LATITUDE, ParameterDirection.Input),
                new OracleParameter("P_CONTRACT_NO", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_CONTRACT_NO == ""? DBNull.Value : ObjGSTRegBO.P_CONTRACT_NO, ParameterDirection.Input),
                new OracleParameter("P_AADHAR_NO", OracleDbType.Int32, 500, ObjGSTRegBO.P_AADHAR_NO == ""? DBNull.Value : ObjGSTRegBO.P_AADHAR_NO, ParameterDirection.Input),
                new OracleParameter("P_GST_STATE_CODE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GST_STATE_CODE == ""? DBNull.Value : ObjGSTRegBO.P_GST_STATE_CODE, ParameterDirection.Input),
                new OracleParameter("P_ENTRY_SOURCE", OracleDbType.Varchar2, 500,ObjGSTRegBO.P_ENTRY_SOURCE == ""? DBNull.Value : ObjGSTRegBO.P_ENTRY_SOURCE, ParameterDirection.Input),
                new OracleParameter("P_USER_ID", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_USER_ID == ""? DBNull.Value : ObjGSTRegBO.P_USER_ID, ParameterDirection.Input),
                new OracleParameter("P_IP_ADDRESS", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_IP_ADDRESS == ""? DBNull.Value : ObjGSTRegBO.P_IP_ADDRESS, ParameterDirection.Input),
                new OracleParameter("P_TFR_FLAG", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_TFR_FLAG == ""? DBNull.Value : ObjGSTRegBO.P_TFR_FLAG, ParameterDirection.Input),
                new OracleParameter("P_TFR_DATE", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_TFR_DATE == ""? DBNull.Value : ObjGSTRegBO.P_TFR_DATE, ParameterDirection.Input),
                new OracleParameter("P_GST_DECLARATION", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GST_DECLARATION == ""? DBNull.Value : ObjGSTRegBO.P_GST_DECLARATION, ParameterDirection.Input),
                new OracleParameter("P_GST_NO", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GSTIN_UIN == ""? DBNull.Value : ObjGSTRegBO.P_GSTIN_UIN, ParameterDirection.Input),
                new OracleParameter("P_BROKER_ID", OracleDbType.Varchar2, 500, ObjGSTRegBO.LV_Broker_ID == ""? DBNull.Value : ObjGSTRegBO.LV_Broker_ID, ParameterDirection.Input),
               // new OracleParameter("P_MAKER_REMARKS", OracleDbType.Varchar2, 500, ObjGSTRegBO.P_GSTIN_UIN == ""? DBNull.Value : ObjGSTRegBO.P_GSTIN_UIN, ParameterDirection.Input),
                new OracleParameter("P_AUTH_ID", OracleDbType.Varchar2, 500, ObjGSTRegBO.Auth_ID == ""? DBNull.Value : ObjGSTRegBO.Auth_ID, ParameterDirection.Input),
                new OracleParameter("P_AUTH_REMARKS", OracleDbType.Varchar2, 500, ObjGSTRegBO.Auth_Remarks == ""? DBNull.Value : ObjGSTRegBO.Auth_Remarks, ParameterDirection.Input),
                new OracleParameter("P_AUTH_STATUS", OracleDbType.Varchar2, 500, ObjGSTRegBO.Auth_Status == ""? DBNull.Value : ObjGSTRegBO.Auth_Status, ParameterDirection.Input),
                new OracleParameter("P_AUTH_DATE", OracleDbType.Date, 500, string.IsNullOrEmpty(ObjGSTRegBO.Auth_DATE)?DBNull.Value:DateTime.ParseExact(ObjGSTRegBO.Auth_DATE, "dd-MM-yyyy", CultureInfo.InvariantCulture), ParameterDirection.Input),
                     new OracleParameter("P_OUTMSG", OracleDbType.Varchar2,500,DBNull.Value, ParameterDirection.Output)
              };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_GSTENTRY_BROKREQ", parameterArray);
                strBrokerCode = Convert.ToString(parameterArray[36].Value) + "" + Convert.ToString(parameterArray[34].Value);
                OUTMSg = Convert.ToString(parameterArray[42].Value);
                //strErrorCode = Convert.ToString(oraparam[81].Value);
                //strErrorMsg = Convert.ToString(oraparam[82].Value);
            }
            catch (Exception ex)
            {
                throw;
            }
            return strBrokerCode;
        }


        public DataSet Get_GST_Details(string BrokerCode,out string reMsg)
        {
            DataSet ds = new DataSet();
            int result;
            string strBrokerCode = string.Empty;
            string StateCode = string.Empty;
            try
            {
                
                OracleParameter[] parameterArray = new OracleParameter[]
              {
                
                new OracleParameter("P_ENTITY_CODE", OracleDbType.Varchar2, 500, BrokerCode == ""? DBNull.Value : BrokerCode, ParameterDirection.Input),
                     new OracleParameter("P_GET_DETAILS", OracleDbType.RefCursor,4000, DBNull.Value,ParameterDirection.Output),
                     new OracleParameter("P_OUTMSG", OracleDbType.Varchar2,500,DBNull.Value, ParameterDirection.Output)
              };
                 ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_GETGST_BROKREQ", parameterArray);

                reMsg = Convert.ToString(parameterArray[2].Value);
                //strErrorCode = Convert.ToString(oraparam[81].Value);
                //strErrorMsg = Convert.ToString(oraparam[82].Value);
            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }

        public string SaveEntityDocData(EntityFile obj, DMSRespBO objEF, SessionBO objsession)
        {
            string outresult = string.Empty;
            try
            {
                int i=0;
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[]
                {
                    new OracleParameter("P_APP_NO", OracleDbType.Varchar2,50 ,obj.Appl_No,ParameterDirection.Input),
                    new OracleParameter("P_HOLDER_TYPE", OracleDbType.Varchar2,50 ,obj.E_CKYCRelTypeCount,ParameterDirection.Input),
                    new OracleParameter("P_CATEGORY", OracleDbType.Varchar2,50 ,obj.E_CKCYCategory,ParameterDirection.Input),
                    new OracleParameter("P_DOC_TYPE", OracleDbType.Varchar2,50 ,obj.E_DocType,ParameterDirection.Input),
                    new OracleParameter("P_KYCDOCVALUE", OracleDbType.Varchar2,50 ,obj.E_CKCYDocCode,ParameterDirection.Input),
                    new OracleParameter("P_FILENAME", OracleDbType.Varchar2,250 ,obj.E_FileName!=null?obj.E_FileName.Trim():"",ParameterDirection.Input),
                    new OracleParameter("P_FILEPATH", OracleDbType.Varchar2,250 ,obj.E_FilePath,ParameterDirection.Input),
                    new OracleParameter("P_KYC_DMS_DOCID", OracleDbType.Varchar2,50 ,objEF.dmsDocId,ParameterDirection.Input),
                    new OracleParameter("P_KYC_DMS_URL", OracleDbType.Varchar2,250 ,objEF.dmsURL,ParameterDirection.Input),
                    new OracleParameter("P_ISADDEDTODMS", OracleDbType.Char,50 ,(objEF.dmsDocId !="null" && objEF.dmsDocId !="")  ?"Y":"N",ParameterDirection.Input),
                    new OracleParameter("P_FORMCODE", OracleDbType.Varchar2,50 ,DBNull.Value,ParameterDirection.Input),
                    new OracleParameter("P_KYCDOCEXPDATE", OracleDbType.Date,50 ,string.IsNullOrEmpty(obj.E_DOC_Expiry_Date)?DBNull.Value:DateTime.ParseExact(obj.E_DOC_Expiry_Date, "dd-MM-yyyy", CultureInfo.InvariantCulture),ParameterDirection.Input),
                    new OracleParameter("P_SOURCE_TYPE", OracleDbType.Varchar2,50 ,"BROKER",ParameterDirection.Input),
                    new OracleParameter("P_SOURCE_SUB_TYPE", OracleDbType.Varchar2,50 ,"BROKER_CODE_REQUEST",ParameterDirection.Input),
                    new OracleParameter("P_KYC_IMAGESEQUENCE", OracleDbType.Varchar2,50 ,DBNull.Value,ParameterDirection.Input),
                    new OracleParameter("P_KYC_IMAGEEXTENSION", OracleDbType.Varchar2,50 ,DBNull.Value,ParameterDirection.Input),
                    new OracleParameter("P_KYC_IMAGE_SUBTYPE", OracleDbType.Varchar2,50 ,DBNull.Value,ParameterDirection.Input),
                    new OracleParameter("P_KYC_IMAGE_EXP_DATE", OracleDbType.Date,50 ,DBNull.Value,ParameterDirection.Input),
                    new OracleParameter("P_KYC_IMAGEGLOBALORLOCAL", OracleDbType.Varchar2,50 ,DBNull.Value,ParameterDirection.Input),
                    new OracleParameter("P_CREATEDBY", OracleDbType.Varchar2,50 ,objsession.EmpCode,ParameterDirection.Input),
                    new OracleParameter("P_CREATEDBYUNAME", OracleDbType.Varchar2,50 ,objsession.EmpName,ParameterDirection.Input),
                    new OracleParameter("P_CREATEDIP", OracleDbType.Varchar2,50 ,objsession.Server_IP,ParameterDirection.Input),
                    new OracleParameter("P_SESSION_ID", OracleDbType.Int64 ,objsession.Session_ID,ParameterDirection.Input),
                    new OracleParameter("P_SOURCE", OracleDbType.Varchar2,50 ,"FD_CORE",ParameterDirection.Input),
                    new OracleParameter("P_FDRNO", OracleDbType.Varchar2,50 ,"",ParameterDirection.Input),
                    new OracleParameter("P_FOLIONO", OracleDbType.Varchar2,50 ,obj.E_DOC_Number,ParameterDirection.Input),
                    new OracleParameter("P_KYC_IMAGEBRANCH", OracleDbType.Varchar2,50 ,DBNull.Value,ParameterDirection.Input),
                    new OracleParameter("P_BO_EXIST_FOLIO_NO",OracleDbType.Varchar2,50,DBNull.Value,ParameterDirection.Input),
                    new OracleParameter("P_OUTMSG", OracleDbType.Varchar2,250 ,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("P_ISMASKED", OracleDbType.Varchar2,50 ,obj.E_IsMasked == "true"?"Y":"N",ParameterDirection.Input),


                };
                i = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_NI_INSERT_DOCUMENTS", param);
               // DataSet ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_NI_INSERT_DOCUMENTS", param);
                if (i == -1)
                {
                    outresult = Convert.ToString(param[28].Value);

                }
                //result = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_NI_INSERT_DOCUMENTS", param);
                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    outresult = Convert.ToString(param[28].Value);

                //}
                return outresult;
            }
            catch (Exception ex)
            {
                throw;
            }
            return outresult;
        }

        #endregion

        #region Broker seq
        public int GetBrokerID(string BrokerCode,out string reMsg)
        {
            DataSet ds = new DataSet();
            int result ; 
            string strBrokerCode = string.Empty;
            string StateCode = string.Empty;
            try
            {

                OracleParameter[] parameterArray = new OracleParameter[]
              {
                  new OracleParameter("Result",OracleDbType.Varchar2,500,DBNull.Value,ParameterDirection.ReturnValue),
                  new OracleParameter("P_BROKER_ID", OracleDbType.Varchar2, 50, BrokerCode, ParameterDirection.Input)
              };
                //object value = OracleHelper.ExecuteScalar(_Connectionstring, CommandType.Text, "SELECT FN_FDCORE_BROKER_ID_BROKREQ(:P_BROKER_ID) FROM dual", parameterArray);

                int i = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "FN_FDCORE_BROKER_ID_BROKREQ", parameterArray);

                reMsg = Convert.ToString(parameterArray[0].Value);
                result = 0;
                //strErrorCode = Convert.ToString(oraparam[81].Value);
                //strErrorMsg = Convert.ToString(oraparam[82].Value);


                //using (OracleConnection conn = new OracleConnection(_Connectionstring))
                //{
                //    conn.Open();

                //    using (OracleCommand cmd = new OracleCommand())
                //    {
                //        cmd.Connection = conn;
                //        cmd.CommandType = CommandType.Text;
                //        cmd.CommandText = "SELECT FN_FDCORE_BROKER_ID_BROKREQ(:P_BROKER_ID) FROM dual";

                //        // Output parameter

                //        cmd.Parameters.Add(new OracleParameter("P_BROKER_CODE", OracleDbType.Varchar2)
                //        {
                //            Direction = ParameterDirection.Input,
                //            Value = "JM00"
                //        });


                //        //cmd.Parameters.Add(outMsgParam);

                //        // Execute the function
                //        object returnValue = cmd.ExecuteScalar();

                //        // Convert result and output message
                //        if (returnValue != null && int.TryParse(returnValue.ToString(), out int parsedResult))
                //        {
                //            result = parsedResult;
                //        }

                //        //reMsg = outMsgParam.Value?.ToString();
                //    }
                //}

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
            
        
       }




        #endregion

    }
}

