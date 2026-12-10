using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models.Error
{
    public enum ErrorCode : int
    {
        #region Common Error = 0
        Success = 000,
        NullParameter = 001,
        ValidationFail,
        DataNotFound,
        DataDuplicate,
        OperationFail,
        #endregion

        #region User Error = 1
        #endregion

        #region Prize Error = 2
        #endregion

        #region Other Error = 10
        #endregion
    }
}
