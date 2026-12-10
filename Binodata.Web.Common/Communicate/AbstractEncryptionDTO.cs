using Binodata.Libary.Utility;
using Newtonsoft.Json;

namespace Binodata.Web.Common.Communicate
{
    public abstract class AbstractEncryptionDTO
    {
        public abstract SimpleEncryption Encryption();

        public string SerialNo { get; set; }

        public static implicit operator bool(AbstractEncryptionDTO thiz)
        {
            return thiz.SerialNo == ValidateSerialNo;
        }

        public string Serial()
        {
            SerialNo = ValidateSerialNo;

            string json = JsonConvert.SerializeObject(this);
            string encodeJson = Encryption().Encrypto(json);
            return encodeJson;
        }
                
        private const string ValidateSerialNo = "hjKSD8626RFGH#@#!@Yfjhsdu9o51fxcs91wx";
    }

    public static class AbstractEncryptionDTOExtension
    {
        public static SubType DeSerialHelper<SubType>(this SubType thiz , string encodeJson)
        {
            AbstractEncryptionDTO dto = thiz as AbstractEncryptionDTO;
            if ( dto == null || string.IsNullOrEmpty(encodeJson))
                return thiz;

            string json = dto.Encryption().Decrypto(encodeJson);
            return JsonConvert.DeserializeObject<SubType>(json);
        }
    }

}