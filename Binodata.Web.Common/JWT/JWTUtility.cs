using Binodata.IoT.Library.Helper;
using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using Jose;
using Newtonsoft.Json;
using System;

namespace Binodata.Web.Common.Jwt
{
    public static class JWTUtility
    {
        /// <summary>
        /// secretKey私有金鑰
        /// privateDTO 私有訊息
        /// </summary>
        public static string Encode(byte[] secretKey, string privateDTO = "")
        {
            return JWT.Encode(new Payload(privateDTO), secretKey, JwsAlgorithm.HS256);
        }

        /// <summary>
        /// JWT的Payload預設是明文傳輸
        /// 若私有訊息不希望別人看見時使用
        /// </summary>
        public static string Encode(byte[] secretKey, AbstractEncryptionDTO privateDTO)
        {
            return JWT.Encode(new Payload(privateDTO.Serial()), secretKey, JwsAlgorithm.HS256);
        }

        /// <summary>
        /// 解鎖 token,攜帶訊息可由Payload取得
        /// </summary>
        public static VOptional<Payload> Decode(byte[] secretKey, string token)
        {
            try
            {
                var result = JsonConvert.DeserializeObject<Payload>( JWT.Decode(token, secretKey) );
                return VOptional<Payload>.Ok(result);
            }
            catch(IntegrityException ex)
            {
                return VOptional<Payload>.Error(ex.Message + "---非法簽章" );
            }
            catch(ArgumentException ex)
            {
                return VOptional<Payload>.Error(ex.Message + "---token損毀");
            }
            catch(Exception ex)
            {
                return VOptional<Payload>.Error(ex.Message);
            }
        }
        

        public static double Unix(this DateTime dateTime)
        {
            return dateTime.ToUniversalTime().Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
        }
    }

    /// <summary>
    /// Payload這個名詞源自JWT協議,非自創
    /// 前五個屬性為建議屬性(但不強迫)
    /// dto為私有屬性,可攜帶私有訊息
    /// </summary>
    public class Payload
    {
        public string iss { get; set; }
        public string aud { get; set; }
        public string sub { get; set; }
        public double iat { get; set; }
        public double exp { get; set; }
        public string dto { get; set; }

        public Payload(string privateDTO)
        {
            iss = "binodata.com";
            aud = "cocoma";
            sub = "cocoma_user";
            iat = DateTimeZoneNow.GetTaipeiDateTime().Unix();
            exp = DateTimeZoneNow.GetTaipeiDateTime().AddHours(24).Unix();
            dto = privateDTO;
        }

        
        public DTO DecodeDTO<DTO>()
            where DTO : AbstractEncryptionDTO, new()
        {
            return new DTO().DeSerialHelper(dto);
        }
    }
}