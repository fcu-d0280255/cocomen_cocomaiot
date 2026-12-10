using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.Exceptions
{
    public class CommException : Exception
    {
        public string ResultMessage { get; set; }
        public int ResultCode { get; set; }
    }
}
