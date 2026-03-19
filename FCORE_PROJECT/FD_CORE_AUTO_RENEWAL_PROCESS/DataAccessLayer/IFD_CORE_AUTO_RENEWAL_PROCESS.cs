using BusinessObject;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IFD_CORE_AUTO_RENEWAL_PROCESS
    {
        int FunctionValidate(string P_END_ENTRY_DT, ref string OutptMsg);
        FD_CORE_AUTO_RENEWAL_PROCESS_BO ProcessData(string P_END_ENTRY_DT, string EmpCode, ref string OutptMsg, ref string P_errmsg);
        int Process_CNT_Data(string P_END_ENTRY_DT, ref string OutptMsg, ref string errmsg);
       DataSet ExportExcel(ref string P_EXP_TO_EXL, ref string OutptMsg);


    }
}
