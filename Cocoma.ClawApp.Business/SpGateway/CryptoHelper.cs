using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Cocoma.ClawApp.Business.SpGateway
{
    public class CryptoHelper
    {
        private string Key { get; }
        private string Iv { get; }

        public CryptoHelper(string key, string iv)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(iv))
            {
                throw new NullReferenceException("Key or Iv is required");
            }
            Key = key;
            Iv = iv;
        }

        public CryptoHelper()
        {
            Key = WebConfigurationManager.AppSettings["Key"];
            Iv = WebConfigurationManager.AppSettings["Vi"];
        }
        #region ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZz
        /// <summary>
        /// 將資料使用 AES 128 雜湊後傳回
        /// </summary>
        /// <param name="dataDictionary">The data dictionary.</param>
        /// <returns></returns>
        public string GetAesString(Dictionary<string, object> dataDictionary)
        {
            var aesCryptoServiceProvider = new AesCryptoServiceProvider
            {
                Key = Encoding.ASCII.GetBytes(Key),
                IV = Encoding.ASCII.GetBytes(Iv)
            };
            var source = string.Join("&", dataDictionary.Select(d => d.Key + "=" + d.Value));
            var dataByteArray = Encoding.UTF8.GetBytes(source);

            string encrypt;
            var sb = new StringBuilder();
            using (var ms = new MemoryStream())
            using (var cryptoStream = new CryptoStream(ms, aesCryptoServiceProvider.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cryptoStream.Write(dataByteArray, 0, dataByteArray.Length);
                cryptoStream.FlushFinalBlock();
                foreach (var d in ms.ToArray())
                {
                    sb.AppendFormat("{0:x2}", d);
                }
                encrypt = sb.ToString();
            }
            return encrypt;
        }

        /// <summary>
        /// Decrypts the aes string.
        /// </summary>
        /// <param name="aesString">The aes string.</param>
        /// <returns></returns>
        public string DecryptAesString(string aesString)
        {
            var dataByteArray = Enumerable.Range(0, aesString.Length / 2)
                 .Select(d => Convert.ToByte(aesString.Substring(d * 2, 2), 16))
                 .ToArray();

            using (var aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(Key);
                aesAlg.IV = Encoding.UTF8.GetBytes(Iv);
                aesAlg.FeedbackSize = 128;
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.None;

                var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                using (var msDecrypt = new MemoryStream(dataByteArray))
                using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (var srDecrypt = new StreamReader(csDecrypt, Encoding.ASCII))
                {
                    return Regex.Replace(srDecrypt.ReadToEnd(), "[^\x0d\x0a\x20-\x7e\t]", "");
                }
            }
        }

        
        #endregion zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz

        
        #region ==== Sha256 加解密 ====

        /// <summary>
        /// 取得 Sha256 字串
        /// </summary>
        /// <param name="aesString">The aes string.</param>
        /// <returns></returns>
        public string GetSha256String(string aesString)
        {
            var source = $"HashKey={Key}&{aesString}&HashIV={Iv}";
            var bytes = Encoding.UTF8.GetBytes(source);
            var hashstring = new SHA256Managed();
            var hash = hashstring.ComputeHash(bytes);
            var sb = new StringBuilder();
            foreach (var d in hash)
            {
                sb.AppendFormat("{0:X2}", d);
            }
            return sb.ToString().ToUpper();
        }


        #endregion ==== Sha256 加解密 ====

        //#region ==== AES256 加解密 ====
        //public string EncryptAES256(string source)//加密 
        //{
        //    byte[] sourceBytes = AddPKCS7Padding(Encoding.UTF8.GetBytes(source), 32);
        //    var aes = new RijndaelManaged();
        //    aes.Key = Encoding.UTF8.GetBytes(sSecretKey);
        //    aes.IV = Encoding.UTF8.GetBytes(iv);
        //    aes.Mode = CipherMode.CBC;
        //    aes.Padding = PaddingMode.None;

        //    ICryptoTransform transform = aes.CreateEncryptor();

        //    return ByteArrayToHex(transform.TransformFinalBlock(sourceBytes, 0, sourceBytes.Length)).ToLower();

        //}

        //public string DecryptAES256(string encryptData)//解密         
        //{
        //    var encryptBytes = HexStringToByteArray(encryptData.ToUpper());
        //    var aes = new RijndaelManaged();
        //    aes.Key = Encoding.UTF8.GetBytes(sSecretKey);
        //    aes.IV = Encoding.UTF8.GetBytes(iv);
        //    aes.Mode = CipherMode.CBC;
        //    aes.Padding = PaddingMode.None;
        //    ICryptoTransform transform = aes.CreateDecryptor();

        //    return Encoding.UTF8.GetString(RemovePKCS7Padding(transform.TransformFinalBlock(encryptBytes, 0, encryptBytes.Length)));
        //}

        //private static byte[] AddPKCS7Padding(byte[] data, int iBlockSize)
        //{
        //    int iLength = data.Length;
        //    byte cPadding = (byte)(iBlockSize - (iLength % iBlockSize));
        //    var output = new byte[iLength + cPadding];
        //    Buffer.BlockCopy(data, 0, output, 0, iLength);
        //    for (var i = iLength; i < output.Length; i++)
        //    {
        //        output[i] = (byte)cPadding;
        //    }
        //    return output;
        //}

        //private static byte[] RemovePKCS7Padding(byte[] data)
        //{
        //    int iLength = data[data.Length - 1];
        //    var output = new byte[data.Length - iLength];
        //    Buffer.BlockCopy(data, 0, output, 0, output.Length);
        //    return output;
        //}

        //private static string ByteArrayToHex(byte[] barray)
        //{
        //    char[] c = new char[barray.Length * 2];
        //    byte b;
        //    for (int i = 0; i < barray.Length; ++i)
        //    {
        //        b = ((byte)(barray[i] >> 4));
        //        c[i * 2] = (char)(b > 9 ? b + 0x37 : b + 0x30);
        //        b = ((byte)(barray[i] & 0xF));
        //        c[i * 2 + 1] = (char)(b > 9 ? b + 0x37 : b + 0x30);
        //    }

        //    return new string(c);
        //}

        //private static byte[] HexStringToByteArray(string hexString)
        //{
        //    int hexStringLength = hexString.Length;
        //    byte[] b = new byte[hexStringLength / 2];
        //    for (int i = 0; i < hexStringLength; i += 2)
        //    {
        //        int topChar = (hexString[i] > 0x40 ? hexString[i] - 0x37 : hexString[i] - 0x30) << 4;
        //        int bottomChar = hexString[i + 1] > 0x40 ? hexString[i + 1] - 0x37 : hexString[i + 1] - 0x30;
        //        b[i / 2] = Convert.ToByte(topChar + bottomChar);
        //    }
        //    return b;
        //}

        //#endregion ==== AES256 加解密 ====
    }
}
