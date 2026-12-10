using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.Extension;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness
{
    public static class ClientNumberServant
    {

        private static Logger logger = LogManager.GetCurrentClassLogger();

        public static Optional<int> CreateNumber(string seqName, DateTime? seqDate = null, bool? isResetByDate = null, int? range = null, int? seed = null, int? incr = null) {

            return logger.Transaction<int>(() =>
            {

                COCOMA_MEMBER_DBEntities db = new COCOMA_MEMBER_DBEntities();

                ObjectParameter newSeqVal = new ObjectParameter("NewSeqVal", typeof(int));
                ObjectParameter errorCode = new ObjectParameter("ErrorCode", typeof(int));
                ObjectParameter errorMessage = new ObjectParameter("ErrorMessage", typeof(string));

                ObjectResult<int?> result = db.usp_GetSeqVal( seqName, seqDate,  isResetByDate, seed,incr,range, newSeqVal, errorCode, errorMessage);
        
                int?  value =  result.AsEnumerable().ToList().FirstOrDefault();

                if (value == 0)
                {
                    return Optional<int>.Ok(int.Parse(newSeqVal.Value.ToString()));
                }

                else {
                    return Optional<int>.Error(errorMessage.Value.ToString(), int.Parse(errorCode.ToString()));
                }
            });
        }


    }
}
