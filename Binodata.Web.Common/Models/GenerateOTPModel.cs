using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;
using Binodata.Libary.Utility;

namespace Binodata.Web.Common.Models
{
    public class GenerateOTPModel : AbstractEncryptionDTO
    {
        public string Email { get; set; }
        public string EmailTitle { get; set; }
        public string PhoneNumber { get; set; }

        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authClient;
        }
    }
}