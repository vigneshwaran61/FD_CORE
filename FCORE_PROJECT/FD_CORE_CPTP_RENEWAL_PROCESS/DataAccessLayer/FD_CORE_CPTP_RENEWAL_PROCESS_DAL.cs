using BusinessObject;
using FD_CORE_DB_HELPER;
using FD_CORE_USER_SESSION;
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
    public class FD_CORE_CPTP_RENEWAL_PROCESS_DAL: IFD_CORE_CPTP_RENEWAL_PROCESS
    {
        ConnectionStringManager strmgr = new ConnectionStringManager();
        string _Connectionstring;
        public FD_CORE_CPTP_RENEWAL_PROCESS_DAL()
        {
            _Connectionstring = strmgr.ConnectionString;
        }
        public int FunctionValidate(string P_END_ENTRY_DATE, ref string OutptMsg)
        {
            int result = 0;
            try
            {
                var END_ENTRY_DT = new DateTime();

                if (P_END_ENTRY_DATE != null)
                {
                    END_ENTRY_DT = DateTime.ParseExact(P_END_ENTRY_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                OracleParameter[] oraParam = new OracleParameter[]
                {
                    new OracleParameter("result", OracleDbType.Varchar2,4000,DBNull.Value,ParameterDirection.ReturnValue),
                    new OracleParameter("P_END_ENTRY_DATE",OracleDbType.Date,END_ENTRY_DT,ParameterDirection.Input)
                };
                result = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "fn_fdcore_process_date_cptp", oraParam);
                OutptMsg = oraParam[0].Value.ToString();
                return result;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no data found"))
                {

                    OutptMsg = ex.Message.ToString();
                    //OutptMsg = "Please check enter only Deposit Status is Live";
                    return result = 0;
                }
                else
                    throw;
            }
        }

        public int ValidateProcess(string P_END_ENTRY_DT, string EmpCode, ref string OutptMsg,ref string OutptMsg1)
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
                    new OracleParameter("P_END_ENTRY_DATE",OracleDbType.Date,END_ENTRY_DT,ParameterDirection.Input),
                    new OracleParameter("P_Global_Username", OracleDbType.Varchar2, 50,EmpCode,ParameterDirection.Input),
                    new OracleParameter("P_OUTMSG", OracleDbType.Varchar2,5000, DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("P_OUTMSG1", OracleDbType.Varchar2,5000, DBNull.Value,ParameterDirection.Output),
                    

                };
                result = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "usp_fdcore_process_cnt_cptp", oraParam);
                OutptMsg = oraParam[2].Value.ToString();
                OutptMsg1 = oraParam[3].Value.ToString();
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

        public int CptpReversalProcessData(string P_END_ENTRY_DT, string EmpCode, ref string OutptMsg,ref string P_CTRL_SHEET)
        {
            int result = 0;
            try
            {
                var P_war_st_date = new DateTime();

                if (P_END_ENTRY_DT != "" || P_END_ENTRY_DT != "null" || P_END_ENTRY_DT != null)
                {

                    P_war_st_date = DateTime.ParseExact(P_END_ENTRY_DT, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                }

                OracleParameter[] oraParam = new OracleParameter[]
                {

                    new OracleParameter("P_END_ENTRY_DT", OracleDbType.Date, 50,P_war_st_date,ParameterDirection.Input),
                    new OracleParameter("P_Global_Username", OracleDbType.Varchar2, 50,EmpCode,ParameterDirection.Input),
                    //new OracleParameter("P_CTRL_SHEET", OracleDbType.Varchar2, 50,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("P_OUTMSG", OracleDbType.Varchar2,5000, DBNull.Value,ParameterDirection.Output),


                };

                result = OracleHelper.ExecuteNonQuery(_Connectionstring, CommandType.StoredProcedure, "usp_fdcore_process_cptp", oraParam);

               // P_CTRL_SHEET = oraParam[2].Value.ToString();
                OutptMsg = oraParam[2].Value.ToString();

                return result;


            }
            catch (Exception ex)
            {

                if (ex.Message.Contains("no data found"))
                {



                    return result = 0 ;
                }
                else
                {
                    throw;
                }
            }
        }

        public DataSet ExportExcel(ref string P_EXP_TO_EXL)
        {
            DataSet ds = new DataSet();
            try
            {
              //  var P_ST_DATE = DateTime.ParseExact(fD_CORE_MULTIPLE_DEPOSIT_BO.P_START_DATE, "yyyy-MM-dd", CultureInfo.InvariantCulture);

                OracleParameter[] parameterArray = new OracleParameter[]
                {
                    new OracleParameter("P_EXP_TO_EXL", OracleDbType.RefCursor, ParameterDirection.Output),


                };
                ds = OracleHelper.ExecuteDataset(_Connectionstring, CommandType.StoredProcedure, "USP_FDCORE_EXP_TO_EXL_RENCPTP", parameterArray);
                return ds;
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
