using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Common.Models
{
    public class DeleteResult : AbstractEncryptionDTO
    {
        public static string Create()
        {
            return (new DeleteResult()).Stringify();
        }
        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authServer;
        }
    }
}