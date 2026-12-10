using Binodata.ClawDevice.Management.Business.Security;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class VirtualExchangeQRListViewModel
    {

        public Guid Guid { get; set; }
        public long PrizeId { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeName { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime DueDateTime { get; set; }
        public string ClientName { get; set; }
        public int Amount { get; set; }

        public Nullable<System.Guid> RecordGUID { get; set; }

        public string RecordCode
        {
            get
            {
                SymmetricEncryption servant = new SymmetricEncryption();

                string GetEncode = servant.Encrypt(RecordGUID.ToString());

                return GetEncode;

            }
        }
    }
}
