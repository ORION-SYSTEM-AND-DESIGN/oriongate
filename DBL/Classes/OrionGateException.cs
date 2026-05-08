using System;

namespace OrionGate.DBL
{
    public class OrionGateException : Exception
    {
        public string ErrorMessage { get; set; }
        public int ErrorNo { get; set; }

        public OrionGateException() { }

        public OrionGateException(int errorNo, string errorMsg)
            : base(string.Format("OrionGate error occured! No:{0}, Message:{1}", errorNo, errorMsg))
        {
            ErrorMessage = errorMsg;
            ErrorNo = errorNo;
        }
    }
}
