using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Common.Models
{
    public class JwtVerifyModel : AbstractEncryptionDTO
    {
        public string Phone { get; set; }
        public string Token { get; set; }

        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authClient;
        }
    }
}


