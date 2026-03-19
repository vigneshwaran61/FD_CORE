using BusinessObject;
using FD_CORE_DB_HELPER;
//using FD_CORE_DB_HELPER;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class FD_CORE_AUTO_RENEWAL_PROCESS_DAL: IFD_CORE_AUTO_RENEWAL_PROCESS
    {
        ConnectionStringManager strmgr = new ConnectionStringManager();
        string _Connectionstring;
        public FD_CORE_AUTO_RENEWAL_PROCESS_DAL()
        {
            _Connectionstring = strmgr.ConnectionString;
        }
        public int FunctionValidate(string P_END_ENTRY_DT, ref string OutptMsg)
        {
            int result = 0;
            try
            {
                var END_ENTRY_DT = new DateTime();

                if (P_END_ENTRY_DT != null)
                {
                    END_ENTRY_DT = DateTime.ParseExact(P_END_ENTRY_DT, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                }
               
                OracleParameter[] oraParam = new OracleParameter[]
                {
                    new OracleParameter("result", OracleDbType.Varchar2,4000,DBNull.Value,ParameterDirection.ReturnValue),
                    new OracleParameter("P_END_ENTRY_DT",OracleDbType.Date,END_ENTRY_DT,ParameterDirection.Input)
                };
                result = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "FN_FDCORE_PROCESS_DATE_ARP", oraParam);
                OutptMsg = oraParam[0].Value.ToString();
                return result;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no data found"))
                {

                    OutptMsg = ex.Message.ToString();
                     return result = 0;
                }
                else
                    throw;
            }
        }

        

        public FD_CORE_AUTO_RENEWAL_PROCESS_BO ProcessData(string P_END_ENTRY_DT, string EmpCode, ref string OutptMsg,ref string P_errmsg)
        {
            int result = 0;
            FD_CORE_AUTO_RENEWAL_PROCESS_BO FD_CORE_AUTO_RENEWAL_PROCESS_BO = new FD_CORE_AUTO_RENEWAL_PROCESS_BO();
            try
            {
                var P_war_st_date = new DateTime();

                if (P_END_ENTRY_DT != "")
                {

                    P_war_st_date = DateTime.ParseExact(P_END_ENTRY_DT, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                OracleParameter[] oraParam = new OracleParameter[]
                {

                    new OracleParameter("P_END_ENTRY_DT", OracleDbType.Date,P_war_st_date,ParameterDirection.Input),
                    new OracleParameter("P_GLOBEL_USER_NAME", OracleDbType.Varchar2, 50,EmpCode,ParameterDirection.Input),
                    new OracleParameter("P_CTRL_SHEET", OracleDbType.Varchar2, 5000,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("P_OUTMSG", OracleDbType.Varchar2, 5000,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("P_errmsg", OracleDbType.Varchar2,5000, DBNull.Value,ParameterDirection.Output),


                };

                _ = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_PROCESS_ARP ", oraParam);

                OutptMsg = oraParam[3].Value.ToString();
                P_errmsg = oraParam[4].Value.ToString();

                FD_CORE_AUTO_RENEWAL_PROCESS_BO = new FD_CORE_AUTO_RENEWAL_PROCESS_BO()
                {
                    P_CTRL_SHEET = oraParam[2].Value.ToString(),

                };
                
                return FD_CORE_AUTO_RENEWAL_PROCESS_BO;
               
            }
            catch (Exception ex)
            {

                if (ex.Message.Contains("no data found"))
                {
                    return FD_CORE_AUTO_RENEWAL_PROCESS_BO;
                }
                else
                {
                    throw;
                }
            }
        }

        public int  Process_CNT_Data(string P_END_ENTRY_DT,ref string OutptMsg,ref string errmsg)
        {
            int result = 0;
           
            try
            {
                var P_war_st_date = new DateTime();

                if (P_END_ENTRY_DT != "")
                {

                    P_war_st_date = DateTime.ParseExact(P_END_ENTRY_DT, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                OracleParameter[] oraParam = new OracleParameter[]
                {

                    new OracleParameter("P_END_ENTRY_DT", OracleDbType.Date,P_war_st_date,ParameterDirection.Input),
                    new OracleParameter("P_OUTMSG", OracleDbType.Varchar2, 5000,DBNull.Value,ParameterDirection.Output),
                    //new OracleParameter("P_OUTMSG1", OracleDbType.Varchar2, 5000,DBNull.Value,ParameterDirection.Output),

                };

                result = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_PROCESS_CNT_ARP ", oraParam);

                OutptMsg = oraParam[1].Value.ToString();
                errmsg = oraParam[2].Value.ToString();

                

                return result;

            }
            catch (Exception ex)
            {

                if (ex.Message.Contains("no data found"))
                {
                    return result=0;
                }
                else
                {
                    throw;
                }
            }
        }

        public DataSet ExportExcel(ref string P_EXP_TO_EXL,ref string OutptMsg)
        {
            DataSet ds = new DataSet();
            try
            {

                OracleParameter[] parameterArray = new OracleParameter[]
                {
                    new OracleParameter("P_EXP_TO_EXL", OracleDbType.RefCursor, ParameterDirection.Output),
                    new OracleParameter("P_OUTMSG", OracleDbType.Varchar2, ParameterDirection.Output),
                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_EXP_TO_EXL_ARP", parameterArray);
                return ds;
                OutptMsg = parameterArray[1].Value.ToString();
            }

            catch (Exception ex)
            {

                if (ex.Message.Contains("ORA"))
                    return ds;
                else
                    throw;
            }
        }
    }
}
