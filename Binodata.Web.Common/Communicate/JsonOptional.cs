using Binodata.Libary.Utility;
using Newtonsoft.Json;
using System.Text;

namespace Binodata.Web.Common.Communicate
{
    public class JsonOptional<T>
    {
        public bool Valid { get; set; }
        public T Value { get; set; }
        public string ErrorMessage { get; set; }

        public static string Stringify(T value)
        {
            JsonOptional<T> result = new JsonOptional<T> { Value = value, Valid = true };
            return JsonConvert.SerializeObject(result);
        }

        public static byte[] UTF8(T value)
        {
            return Encoding.UTF8.GetBytes( Stringify(value) );
        }

        public static string Error(string errorMessage)
        {
            JsonOptional<T> error = new JsonOptional<T> { ErrorMessage = errorMessage, Valid = false };
            return JsonConvert.SerializeObject(error);
        }

        public static VOptional<T> Deserialize(string json)
        {
            var result = JsonConvert.DeserializeObject< JsonOptional<T> >(json);
            if (result == null)
                return VOptional<T>.Error("Opps!! Json format error");
            else if (result.Valid)
                return VOptional<T>.Ok( result.Value );
            else
                return VOptional<T>.Error( result.ErrorMessage );
        }

        public static VOptional<T> Deserialize(byte[] utf8)
        {
            return Deserialize( Encoding.UTF8.GetString(utf8) );
        }
    }
}