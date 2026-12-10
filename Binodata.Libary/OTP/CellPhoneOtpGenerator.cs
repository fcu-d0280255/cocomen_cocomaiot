using Binodata.IoT.Library.Helper;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Binodata.Libary.Otp
{
    /// <summary>
    /// Cell phone one time password generator
    /// </summary>
    public class CellPhoneOtpGenerator
    {
        /// <summary>
        /// Word array
        /// </summary>
        private static readonly string[] Words = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };

        /// <summary>
        /// 
        /// </summary>
        public string CellPhoneNumber { private get; set; }

        /// <summary>
        /// Otp prefix 
        /// </summary>
        public int OTPPrefixLength { private get; set; }


        /// <summary>
        /// 產生OTP Code 
        /// </summary>
        /// <returns></returns>
        public OTPCode GenerateCode()
        {

            OTPCode otpCode = new OTPCode();
            otpCode.MaskCode = SufixCodeGenerate(CellPhoneNumber);
            otpCode.DisplayCode = PrefixCodeGenerate(OTPPrefixLength);

            return otpCode;
        }



        /// <summary>
        /// 前碼產生
        /// </summary>
        /// <param name="codeLength">前碼的長度</param>
        /// <returns></returns>
        private static string PrefixCodeGenerate(int codeLength)
        {
            Random r = new Random();
            string result = string.Empty;
            for (int i = 0; i < codeLength; i++)
            {
                string word = Words[r.Next(0, Words.Length)];
                result += word;
            }

            return result.ToUpper();
        }


        /// <summary>
        /// 後碼產生
        /// </summary>
        /// <param name="cellPhone">提供手機號碼</param>
        /// <returns></returns>
        private static string SufixCodeGenerate(string cellPhone)
        {
            HMAC alg = new HMACSHA1(Encoding.UTF8.GetBytes(cellPhone));
            string input = Guid.NewGuid().ToString();
            byte[] hashBytes = alg.ComputeHash(Encoding.UTF8.GetBytes(input));
            byte[] result = new byte[8 + hashBytes.Length];
            DateTime expireDate = DateTimeZoneNow.GetTaipeiDateTime();
            hashBytes.CopyTo(result, 8);
            BitConverter.GetBytes(expireDate.Ticks).CopyTo(result, 0);
            // Use a bitwise operation to get a representative binary code from the hash
            // Refer section 5.4 at http://tools.ietf.org/html/rfc4226#page-7
            int offset = hashBytes[19] & 0xf;
            int binaryCode = (hashBytes[offset] & 0x7f) << 24
                | (hashBytes[offset + 1] & 0xff) << 16
                | (hashBytes[offset + 2] & 0xff) << 8
                | (hashBytes[offset + 3] & 0xff);

            // Generate the OTP using the binary code. As per RFC 4426 [link above] "Implementations MUST extract a 6-digit code at a minimum
            // and possibly 7 and 8-digit code"

            int otp = binaryCode % (int)System.Math.Pow(10, 6); // where 5 is the password length

            return otp.ToString().PadLeft(6, '0');
        }
    }
}
