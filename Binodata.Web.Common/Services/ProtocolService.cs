using System;
using System.Net;
using Binodata.Libary.Utility;
using Binodata.Web.Common.Communicate;
using System.Text;
using Newtonsoft.Json;
using System.Web.Configuration;
using System.IO;
using System.Web.Script.Serialization;

namespace Binodata.MetaTech.Common.Services
{
    public static class ProtocolService
    {
        public static string CommServerAuth = WebConfigurationManager.AppSettings["CommServerAuthValue"];

        public static VOptional<R> EncryptionPost<T, R>(T model, string url, int timeOutSec = 90)
            where T : AbstractEncryptionDTO
            where R : AbstractEncryptionDTO, new()
        {
            try
            {
                HttpWebRequest request = HttpWebRequest.Create(url) as HttpWebRequest;
                request.Timeout = timeOutSec * 1000;
                return request.Post(model.UTF8()).EncryptionRead<R>();
            }
            catch (Exception ex)
            {
                return VOptional<R>.Error(ex.Message);
            }
        }

        public static string TextGet(string url, int timeOutSec = 90)
        {
            WebResponse response = Get(url, timeOutSec);

            return Encoding.UTF8.GetString(response.ReadBody());
        }

        public static T JsonGet<T>(string url, int timeOutSec = 90)
        {
            string json = TextGet(url, timeOutSec);

            return JsonConvert.DeserializeObject<T>(json);
        }


        private static WebResponse Post(this HttpWebRequest request, byte[] body)
        {
            request.Method = "post";
            request.ContentType = "application/json ; charset=utf-8";
            request.ContentLength = body.Length;
            using (var stream = request.GetRequestStream())
            {
                stream.Write(body, 0, body.Length);
            }

            return request.GetResponse();
        }

        private static WebResponse Get(string url, int timeOutSec = 90)
        {
            HttpWebRequest request = HttpWebRequest.Create(url) as HttpWebRequest;
            request.Timeout = timeOutSec * 1000;
            request.Method = "get";
            request.Headers.Add("Authorization", CommServerAuth);

            return request.GetResponse();
        }


        private static VOptional<T> EncryptionRead<T>(this WebResponse response)
            where T : AbstractEncryptionDTO, new()
        {
            return WebOptional.Deserialize<T>(response.ReadBody());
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