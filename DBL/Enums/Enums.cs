namespace OrionGate.DBL.Enums
{
    public enum UserLoginStatus { Ok = 0, ChangePassword = 1, PassExpired = 2, UserLocked = 3, AttemptsExceeded = 4 }

    public enum ListItemType
    {
        Users = 1,
        Profiles = 2,
        Ccy = 3,
    }

    public enum McCategory
    {
        Supervisor = 0,
        Security = 1,
        Transactions = 2
    }
    public enum Group
    {
        Profiles = 10,
        Users = 11,
        ProfileAccess = 12,
    }
    public enum DataTypes
    {
        Text = 1,
        Date = 2,
        Boolean = 3,
        List = 4
    }

    public enum AdminData
    {
        Users = 0,
        UserGroup = 1,
    }

    public enum AccessRights
    {
        Grant = 1,
        Revoke = 2,
    }

    public enum AdminDashBoard
    {
        Month = 0,
        Year = 1,
        ClientGroup = 2,
    }

    public enum CBSReqType
    {
        QueryBalnce = 1,
        Post = 2,
        MiniStatement = 3,
        FullStatement = 4,
        QueryAccount = 5,
        LoanStatement = 6,
    }

    public enum PaymentType
    {
        OBRCustom = 14,
        OBRDomestic = 15,
        Payway = 16,
    }

    public enum ListReports
    {
        Reports = 7,
        Operators = 8,
        Clients = 9,
        AdminReports = 10,
        UserGroup = 11,
        UsersByGroup = 12,
        UserList = 30,
        ClientList = 31
    }
    public enum AuditStat
    {
        Created = 1,
        Modified = 2,
        Deleted = 3,
        Viewed = 4,
        Approved = 5,
        Rejected = 6,
        Activated = 7,
        Blocked = 8,
        ResetPassword = 9,
        LoggedIn = 10,
        LoggedOut = 11,
        VerifiedOTP = 12,
        ResendOPT = 13,
        Downloaded = 14,
        RegisteredCustomer = 15,
        ERROR = 16,
    }

    public enum RswitchTxnType
    {
        pacs_007_001_09 = 100,//Payment reversal
        pacs_007_001_10 = 200,//Payment reversal Incoming Transfer Being Reversed
        pacs_008_001_08 = 300,//Incoming Transfer
        pacs_002_001_10 = 400,//Payment Status Report
        acmt_006_001_06 = 500,//Account Modification
        acmt_014_001_02 = 600,//Account Opening acmt.014.001.02
        acmt_011_001_02 = 700,//Account Opening acmt.011.001.02 Reject 
    }
}
