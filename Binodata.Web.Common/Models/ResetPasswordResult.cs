using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Common.Models
{
    public class ResetPasswordResult : AbstractEncryptionDTO
    {
        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authServer;
        }
    }
}