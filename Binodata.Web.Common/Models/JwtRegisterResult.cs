using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Common.Models
{
    public class JwtRegisterResult : AbstractEncryptionDTO
    {
        public string OTP { get; set; }
        public string KmsGID { get; set; }

        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authServer;
        }
    }
}