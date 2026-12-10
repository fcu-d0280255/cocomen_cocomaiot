using System.Text;
using Binodata.Libary.Utility;
using Newtonsoft.Json;

namespace Binodata.Web.Common.Communicate
{
    public class WebOptional
    {
        public bool Valid { get; set; }
        public string Encryption { get; set; }
        public string ErrorMessage { get; set; }
        public int ErrorCode { get; set; }

        public static string Error(string errorMessage, int ErrorCode=-1)
        {
            WebOptional error = new WebOptional { ErrorMessage = errorMessage, Valid = false, ErrorCode = ErrorCode };
            return JsonConvert.SerializeObject(error);
        }
        

        public static VOptional<T> Deserialize<T>(string json)
            where T : AbstractEncryptionDTO, new()
        {
            WebOptional result = JsonConvert.DeserializeObject<WebOptional>(json);
            return result.Get<T>();
        }

        public static VOptional<T> Deserialize<T>(byte[] utf8)
            where T : AbstractEncryptionDTO, new()
        {
            return Deserialize<T>( Encoding.UTF8.GetString(utf8) );
        }
    }

    public static class WebOptionalExtension
    {
        public static string Stringify(this AbstractEncryptionDTO encryptionDTO)
        {
            WebOptional result = new WebOptional { Encryption = encryptionDTO.Serial(), Valid = true };
            return JsonConvert.SerializeObject(result);
        }

        public static byte[] UTF8(this AbstractEncryptionDTO encryptionDTO)
        {
            return Encoding.UTF8.GetBytes(Stringify(encryptionDTO));
        }

        public static VOptional<T> Get<T>(this WebOptional optional)
            where T : AbstractEncryptionDTO, new()
        {
            if (optional == null)
                return VOptional<T>.Error("Opps!! Json Format Error...");
            else if (optional.Valid == false)
                return VOptional<T>.Error(optional.ErrorMessage, optional.ErrorCode);

            T value = (new T()).DeSerialHelper(optional.Encryption);
            if (value != null && value)
                return VOptional<T>.Ok(value);
            else
                return VOptional<T>.Error("Opps!! EncryptionDTO Format Error...");
        }
    }
}