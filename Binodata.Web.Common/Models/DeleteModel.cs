using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Common.Models
{
    public class DeleteModel : AbstractEncryptionDTO
    {
        public string Account { get; set; }
        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authClient;
        }
    }
}