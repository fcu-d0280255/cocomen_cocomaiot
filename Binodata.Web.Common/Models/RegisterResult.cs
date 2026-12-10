using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Common.Models
{
    public class RegisterResult : AbstractEncryptionDTO
    {
        public static string OK()
        {
            return ( new RegisterResult() ).Stringify();
        }

        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authServer;
        }
    }
}