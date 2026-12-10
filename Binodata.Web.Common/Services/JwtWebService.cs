using Binodata.IoT.Library.NetWork.Http;
using Binodata.Libary.Utility;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Configure;
using Binodata.Web.Common.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Binodata.Web.Common.Services
{
    public static class JwtWebService
    {
        public static VOptional<JwtRegisterResult> RegisterOTP(string phone)
        {
            return ProtocolService.EncryptionPost<JwtRegisterModel, JwtRegisterResult>
            (
                new JwtRegisterModel { Phone = phone },
                IWebConfigure.AuthServerDomainName() + "/JWT/RegisterOTP"
            );
        }

        public static VOptional<JwtLoginResult> OTPLogin(string phone, string otp)
        {
            return ProtocolService.EncryptionPost<JwtLoginModel, JwtLoginResult>
            (
                new JwtLoginModel { Phone = phone, OTP = otp },
                IWebConfigure.AuthServerDomainName() + "/JWT/OTPLogin"
            );
        }

        public static VOptional<JwtVerifyResult> VerifyToken(string phone, string Token)
        {
            return ProtocolService.EncryptionPost<JwtVerifyModel, JwtVerifyResult>
            (
                new JwtVerifyModel { Phone = phone, Token = Token },
                IWebConfigure.AuthServerDomainName() + "/JWT/VerifyToken"
            );
        }

        public static string StatusStr(string kmsgid)
        {
            string CommServerAuth = WebConfigurationManager.AppSettings["CommServerAuthValue"];
            string url = "http://api.kotsms.com.tw/msgstatus.php?username=cocomeniot&password=60264912cocomen&kmsgid=" + kmsgid;
            HttpWebRequest request = HttpWebRequest.Create(url) as HttpWebRequest;
            request.Timeout = 90*3000;
            request.Method = "get";
            request.Headers.Add("Authorization", CommServerAuth);
            WebResponse response = request.GetResponse();
            var result = Encoding.UTF8.GetString(response.ReadBody()).Trim();
            string[] tokens = result.Split(new char[] { '=' });

            return tokens[1];
        }

        private static byte[] ReadBody(this WebResponse response)
        {
            byte[] result = new byte[InitBufferSize];
            int totalLen = ReadAll(response, ref result);

            Array.Resize(ref result, totalLen);
            return result;
        }

        private static int ReadAll(this WebResponse response, ref byte[] result)
        {
            int totalLen = 0;
            using (var stream = response.GetResponseStream())
            {
                int readLen = 0;
                while ((readLen = stream.Read(result, totalLen, BlockSize)) != 0)
                {
                    totalLen += readLen;
                    if ((result.Length - totalLen) <= BlockSize)
                        Array.Resize(ref result, result.Length * 2);
                }
            }
            return totalLen;
        }

        private const int InitBufferSize = 1024;
        private const int BlockSize = InitBufferSize / 8;
    }
}