using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.Security
{
    /// <summary>
    /// 
    /// </summary>
    public class SymmetricEncryption : IDisposable
    {

        SymmetricAlgorithm symmetricAlgorithm = null;

        /// <summary>
        /// 
        /// </summary>
        public SymmetricEncryption()
        {
            //default is des
            symmetricAlgorithm = new DESCryptoServiceProvider();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="desAlgorithm"></param>
        public SymmetricEncryption(SymmetricAlgorithm desAlgorithm)
        {
            symmetricAlgorithm = desAlgorithm;
        }

        private string GetKey()
        {
            return "!QAZ@WSX";
        }

        private string GetIV()
        {
            return "@WSX1qaz";
        }

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="macAddress"></param>
        /// <returns></returns>
        public string Encrypt(string clearText)
        {
            symmetricAlgorithm.Key = Encoding.ASCII.GetBytes(GetKey());
            symmetricAlgorithm.IV = Encoding.ASCII.GetBytes(GetIV());
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    byte[] dataByteArray = Encoding.UTF8.GetBytes(clearText);
                    cs.Write(dataByteArray, 0, dataByteArray.Length);
                    cs.FlushFinalBlock();
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="encryptText"></param>
        /// <returns></returns>
        public string Decrypt(string secret)
        {
            symmetricAlgorithm.Key = Encoding.ASCII.GetBytes(GetKey());
            symmetricAlgorithm.IV = Encoding.ASCII.GetBytes(GetIV());

            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    byte[] dataByteArray = Convert.FromBase64String(secret);
                    cs.Write(dataByteArray, 0, dataByteArray.Length);
                    cs.FlushFinalBlock();
                    string text = Encoding.UTF8.GetString(ms.ToArray());
                    return text;
                }
            }

        }


        public void Dispose()
        {
            if (symmetricAlgorithm != null)
            {
                symmetricAlgorithm.Dispose();
            }
        }
    }
}
