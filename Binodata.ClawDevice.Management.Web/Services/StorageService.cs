using Binodata.Web.Common.Configure;
using Binodata.Web.Common.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Configuration;

namespace Binodata.ClawDevice.Management.Web.Services
{
    public static class StorageService
    {
        public static IStorageService Create(HttpServerUtilityBase utility)
        {
            switch (IWebConfigure.Storage())
            {

                case "ftp":
                    return new FTP();

                default:
                    return new NullStorage();
            }
        }

        public static byte[] ReadToEnd(this Stream stream)
        {
            byte[] buffer = new byte[4096];
            using (MemoryStream ms = new MemoryStream())
            {
                int read = 0;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                    ms.Write(buffer, 0, read);

                return ms.ToArray();
            }
        }

        public static void CopyTo(this Stream source, Stream target)
        {
            byte[] buffer = new byte[4096];

            int read = 0;
            while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
                target.Write(buffer, 0, read);
        }
    }

    class FTP : IStorageService
    {
        public void Save(Stream stream, string filename)
        {
            FtpWebRequest request = CreateRequest(filename);
            request.Method = WebRequestMethods.Ftp.UploadFile;

            using (Stream upload = request.GetRequestStream())
            {
                stream.CopyTo(upload);
            }
        }

        public byte[] Load(string filename)
        {
            FtpWebRequest request = CreateRequest(filename);
            request.Method = WebRequestMethods.Ftp.DownloadFile;

            using (Stream download = request.GetResponse().GetResponseStream())
            {
                return download.ReadToEnd();
            }
        }

        public void Remove(string filename)
        {
            FtpWebRequest request = CreateRequest(filename);
            request.Method = WebRequestMethods.Ftp.DeleteFile;

            request.GetResponse();
        }

        private static FtpWebRequest CreateRequest(string filename)
        {
            var ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
            var FTPaccount = WebConfigurationManager.AppSettings["FTPaccount"];
            var FTPpassword = WebConfigurationManager.AppSettings["FTPpassword"];

            //FtpWebRequest request = FtpWebRequest.Create("ftp://54.199.243.154/upload/" + filename ) as FtpWebRequest;//AWS,取決防火牆設定,未必可連
            FtpWebRequest request = FtpWebRequest.Create("ftp://" + ftpPath + "/upload/Device/" + filename) as FtpWebRequest;//私有,一定可連

            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.KeepAlive = true;
            request.Credentials = new NetworkCredential(FTPaccount, FTPpassword);
            request.UseBinary = true;
            request.UsePassive = true;
            request.Timeout = 60 * 1000;

            return request;
        }

        public void Save(string base64, string filename)
        {
            byte[] data = Convert.FromBase64String(base64);
            MemoryStream stream = new MemoryStream(data);

            FtpWebRequest request = CreateRequest(filename);
            request.Method = WebRequestMethods.Ftp.UploadFile;
            using (Stream upload = request.GetRequestStream())
            {
                stream.WriteTo(upload);
            }
        }
    }

    class NullStorage : IStorageService
    {
        public byte[] Load(string filename)
        {
            throw new NotImplementedException();
        }

        public void Remove(string filename)
        {
            throw new NotImplementedException();
        }

        public void Save(string base64, string filename)
        {
            throw new NotImplementedException();
        }

        public void Save(Stream stream, string filename)
        {
            throw new NotImplementedException();
        }
    }
}