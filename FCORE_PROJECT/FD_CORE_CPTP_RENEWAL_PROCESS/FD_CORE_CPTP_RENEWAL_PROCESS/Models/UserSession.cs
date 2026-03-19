using Extension;
using FD_CORE_MENU;
using Microsoft.AspNetCore.Http;
using System;

namespace FD_CORE_CPTP_RENEWAL_PROCESS.Models
{
    public class UserSession
    {

        public UserSession()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        long _Pk_Session_ID;

        public long Pk_Session_ID
        {
            get { return _Pk_Session_ID; }
            set { _Pk_Session_ID = value; }
        }


        string _EmailID;

        public string EmailID
        {
            get { return _EmailID; }
            set { _EmailID = value; }
        }
        string _MobileNo;

        public string MobileNo
        {
            get { return _MobileNo; }
            set { _MobileNo = value; }
        }

        string _Server_IP;

        public string Server_IP
        {
            get { return _Server_IP; }
            set { _Server_IP = value; }
        }
        string _Server_Domain;

        public string Server_Domain
        {
            get { return _Server_Domain; }
            set { _Server_Domain = value; }
        }
        string _DataBase_Access;

        public string DataBase_Access
        {
            get { return _DataBase_Access; }
            set { _DataBase_Access = value; }
        }
        string _ServerInstanceName;

        public string ServerInstanceName
        {
            get { return _ServerInstanceName; }
            set { _ServerInstanceName = value; }
        }
        string _ClientIP_Address;

        public string ClientIP_Address
        {
            get { return _ClientIP_Address; }
            set { _ClientIP_Address = value; }
        }
        string _Client_Mac_Address;

        public string Client_Mac_Address
        {
            get { return _Client_Mac_Address; }
            set { _Client_Mac_Address = value; }
        }
        string _BrowserType;

        public string BrowserType
        {
            get { return _BrowserType; }
            set { _BrowserType = value; }
        }
        string _BrowserVersion;

        public string BrowserVersion
        {
            get { return _BrowserVersion; }
            set { _BrowserVersion = value; }
        }
        string _BrowserMajorVersion;

        public string BrowserMajorVersion
        {
            get { return _BrowserMajorVersion; }
            set { _BrowserMajorVersion = value; }
        }
        string _BrowserMinorVersion;

        public string BrowserMinorVersion
        {
            get { return _BrowserMinorVersion; }
            set { _BrowserMinorVersion = value; }
        }
        string _UserAgent;

        public string UserAgent
        {
            get { return _UserAgent; }
            set { _UserAgent = value; }
        }
        string _UserMAC;

        public string UserMAC
        {
            get { return _UserMAC; }
            set { _UserMAC = value; }
        }
        string _Active;

        public string Active
        {
            get { return _Active; }
            set { _Active = value; }
        }
        string _SSO_AuthKey;

        public string SSO_AuthKey
        {
            get { return _SSO_AuthKey; }
            set { _SSO_AuthKey = value; }
        }
        string _IIS_Session_ID;

        public string IIS_Session_ID
        {
            get { return _IIS_Session_ID; }
            set { _IIS_Session_ID = value; }
        }
        string _FormCode;

        public string FormCode
        {
            get { return _FormCode; }
            set { _FormCode = value; }
        }

        public string Entity_Type_Code { get; set; }
        public string Entity_Id { get; set; }
        public string Entity_Name { get; set; }
        public string CreatedIP { get; set; }
        public string CreatedByUName { get; set; }
        public string CreatedType { get; set; }
        public long Session_ID { get; set; }
        public string CreatedBy { get; set; }
        public string Source { get; set; } = "FD_Core_Migration";
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string Depname { get; set; }
        public string Branch { get; set; }
        public string Branchname { get; set; }
        public string GroupCode { get; set; }
        public string RequestedUrl { get; set; }
        public string Mainmenu { get; set; }
        public string Submenu { get; set; }
        public int Add { get; set; }
        public int Modify { get; set; }
        public int Save { get; set; }
        public int Query { get; set; }
        public int PRT { get; set; }
        public int Access_Level { get; set; }
        public string USER_FORM_ACCESS_LEVEL { get; set; }
        public string Result { get; set; }
        public string LastLoginDateTime { get; set; }
        public string MenuId { get; set; }
        public string ProgramId { get; set; }

        public FD_Menu fD_Menu { get; set; }

        public UserSession GetUserSession(HttpContext ctx)
        {
            try
            {
                UserSession obj = ctx.Session.GetObject<UserSession>("UserSessionDetails");
                //obj.fD_Menu = ctx.Session.GetObject<FD_Menu>("UserMenuDetails");
                return obj;
            }
            catch (Exception)
            {
                return null;
            }

        }

        //public FD_Menu GetMenuDetails(HttpContext ctx)
        //{
        //    //fD_Menu = ctx.Session.GetObject<FD_Menu>("UserMenuDetails");
        //    FD_UserDetails fD_UserDetails = new FD_UserDetails();
        //    FD_Menu fD_Menu = new FD_Menu();
        //    SessionBO objsession = ctx.Session.GetObject<SessionBO>("UserSessionDetails");

        //    if (objsession.EmpCode != null)
        //    {
        //        fD_UserDetails.UserId = objsession.EmpCode;
        //        fD_UserDetails.GroupCode = objsession.GroupCode;
        //        fD_UserDetails.EmpName = objsession.EmpName;
        //        fD_UserDetails.DepartmentName = objsession.Depname;
        //        fD_UserDetails.BranchCode = objsession.Branch;
        //        fD_UserDetails.BranchName = objsession.Branchname;

        //        fD_Menu = ctx.Session.GetObject<FD_Menu>("UserMenuDetails");
        //        //if (fD_Menu.subMenu != null)
        //        //{
        //        //    ctx.Session.SetObject("UserMenuDetails", fD_Menu);
        //        //}
        //    }
        //    return fD_Menu;
        //}


    }


}
