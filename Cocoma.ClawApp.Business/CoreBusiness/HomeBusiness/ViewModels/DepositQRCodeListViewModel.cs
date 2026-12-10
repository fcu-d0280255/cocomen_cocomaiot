using Binodata.ClawDevice.Management.Business.Security;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels
{
    public class DepositQRCodeListViewModel
    {
        public int Deposit { get; set; }
        public int StatusId { get; set; }
        public string statusName
        {
            get
            {
                var APPstasus = GeneralConstType.GetAPPStatusTypeName(StatusId);

                return APPstasus;
            }
        }
        public string MemberAccount { get; set; }

        public System.DateTime CreateDateTime { get; set; }
        public System.DateTime UpdateDateTime { get; set; }
        public Nullable<System.DateTime> DueDateTime { get; set; }

        public Nullable<System.Guid> TaskGUID { get; set; }

        public string TaskCode
        {
            get
            {
                SymmetricEncryption servant = new SymmetricEncryption();

                string GetEncode = servant.Encrypt(TaskGUID.ToString());

                return GetEncode;

            }
        }
    }
}
