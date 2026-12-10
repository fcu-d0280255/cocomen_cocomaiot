using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;


namespace Binodata.Web.Common.Models
{
    public class ResetPasswordModel : AbstractEncryptionDTO
    {
        public string Account { get; set; }
        public string Password { get; set; }

        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authClient;
        }
    }
}