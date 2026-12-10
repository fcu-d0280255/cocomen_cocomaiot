using Binodata.Libary.Utility;
using Binodata.Web.Common.SymmetryEncryption;
using System.Web;

namespace Binodata.Web.Common.Communicate
{
    public class RequestDTO<SubType> : AbstractEncryptionDTO
        where SubType : new()
    {
        public string Cookie { get; set; }
        public string ReturnUrl { get; set; }
        
        public string UrlEncode()
        {
            return HttpUtility.UrlEncode( Serial() );
        }

        public static SubType DeSerial(string encodeJson)
        {
            return new SubType().DeSerialHelper(encodeJson);
        }

        public override SimpleEncryption Encryption()
        {
            return EncryptionTools.authClient;
        }
    }
}