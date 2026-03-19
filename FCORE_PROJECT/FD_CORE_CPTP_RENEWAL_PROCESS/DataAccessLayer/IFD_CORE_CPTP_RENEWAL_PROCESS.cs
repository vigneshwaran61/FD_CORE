using BusinessObject;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IFD_CORE_CPTP_RENEWAL_PROCESS
    {
        int FunctionValidate(string P_END_ENTRY_DATE, ref string OutptMsg);
        int ValidateProcess(string P_END_ENTRY_DT, string EmpCode, ref string OutptMsg,ref string OutptMsg1);
        int CptpReversalProcessData(string P_END_ENTRY_DT, string EmpCode, ref string OutptMsg, ref string P_CTRL_SHEET);
        DataSet ExportExcel( ref string P_EXP_TO_EXL);
    }
}
