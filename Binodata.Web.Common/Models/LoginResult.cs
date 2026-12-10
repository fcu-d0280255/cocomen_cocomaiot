using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.SymmetryEncryption;

namespace Binodata.Web.Common.Models
{
    public class LoginResult : AbstractEncryptionDTO
    {
        public string UserId { get; set; }
        public string Account { get; set; }
        public string NickName { get; set; }
        public string[] Roles { get; set; }

        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authServer;
        }

        public static LoginResult Anonymous()
        {
            return new LoginResult {

                Account = "Anonymous",
                NickName = "Anonymous",
                Roles = new string[] { "Anonymous" }
            };
        }
    }
}