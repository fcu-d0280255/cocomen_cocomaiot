using System;


namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Error
{
    public class AuthenticationException : Exception
    {
        public AuthenticationException(string ErrorMessage, int ErrorCode)
            :base(ErrorMessage)
        {
            this.ErrorCode = ErrorCode;
        }

        public int ErrorCode { get; private set; }
    }
}
