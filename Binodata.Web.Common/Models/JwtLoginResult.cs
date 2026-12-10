using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Common.Models
{
    public class JwtLoginResult : AbstractEncryptionDTO
    {
        public string Token { get; set; }

        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authServer;
        }
    }
}