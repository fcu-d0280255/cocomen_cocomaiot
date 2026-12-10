using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace Binodata.Libary.Utility
{
    public class SimpleEncryption
    {
        /// <summary>
        /// 如果不傳入Key和IV,那會自動產生Key和IV
        /// 但這也代表必須保留同一實體做加解密
        /// </summary>
        public SimpleEncryption()
        {
            algorithm.GenerateKey();
            algorithm.GenerateIV();
        }

        public SimpleEncryption(string Key, string IV)
        {
            GenerateKey(Key);
            GenerateIV(IV);
        }
        
        public string Encrypto(string source)
        {
            using ( EncryptoMethod encrypto = new EncryptoMethod(algorithm) )
            {
                return encrypto.Excute(source);
            }
        }

        public string Decrypto(string source)
        {
            using ( DecryptoMethod decrypto = new DecryptoMethod( source, algorithm))
            {
                return decrypto.Excute();
            }
        }

       private static string MatchLength(string source, int length)
        {
            if ( source.Length > length)
                return source.Substring(0, length);
            else
                return source.PadRight(length);
        }
           
        private void GenerateKey(string Key)
        {
            algorithm.GenerateKey();
            algorithm.Key = ASCIIEncoding.ASCII.GetBytes( MatchLength(Key, algorithm.Key.Length) );
        }

        private void GenerateIV(string IV)
        {
            algorithm.GenerateIV();
            algorithm.IV = ASCIIEncoding.ASCII.GetBytes( MatchLength(IV, algorithm.IV.Length));
        }

        private readonly SymmetricAlgorithm algorithm = new RijndaelManaged();
    }

    class DecryptoMethod : IDisposable
    {
        public DecryptoMethod(string source, SymmetricAlgorithm algorithm)
        {
            byte[] bytIn = Convert.FromBase64String(source);
            ms = new MemoryStream(bytIn, 0, bytIn.Length);
            cs = new CryptoStream(ms, algorithm.CreateDecryptor(), CryptoStreamMode.Read);
            gzip = new GZipStream(cs, CompressionMode.Decompress);
        }

        public void Dispose()
        {
            gzip.Dispose();
            cs.Dispose();
            ms.Dispose();
        }

        public string Excute()
        {
            using (StreamReader sr = new StreamReader(gzip))
            {
                return sr.ReadToEnd().UnSalt();
            }
        }

        private readonly MemoryStream ms;
        private readonly CryptoStream cs;
        private readonly GZipStream gzip;
    }

    class EncryptoMethod : IDisposable
    {
        public EncryptoMethod(SymmetricAlgorithm algorithm)
        {
            ms = new MemoryStream();
            cs = new CryptoStream(ms, algorithm.CreateEncryptor(), CryptoStreamMode.Write);
        }

        public void Dispose()
        {
            cs.Dispose();
            ms.Dispose();
        }

        public string Excute(string source)
        {
            using (GZipStream gzip = new GZipStream(cs, CompressionMode.Compress))
            {
                byte[] bytIn = UTF8Encoding.UTF8.GetBytes(source.Salt());
                gzip.Write(bytIn, 0, bytIn.Length);
            }
            return Convert.ToBase64String(ms.ToArray());
        }
        
        private readonly MemoryStream ms;
        private readonly CryptoStream cs;
    }

    static class StringExtension
    {
        public static string Reverse(this string s)
        {
            char[] arr = s.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }

        public static string UnSalt(this string salt)
        {
            return salt.Substring(Guid.NewGuid().ToString().Length).Reverse();
        }

        public static string Salt(this string source)
        {
            return Guid.NewGuid().ToString() + source.Reverse();
        }
    }
}
