using Binodata.Web.Common.Configure;
using Binodata.Web.Common.Interface;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Configuration;

namespace Cocoma.ClawApp.ShoppingMall.Web.Services
{
    public static class StorageService
    {
        public static IStorageService Create(HttpServerUtilityBase utility, string folder)
        {
            switch (IWebConfigure.Storage())
            {
                case "local":
                    return new LocalStorage(utility);

                case "database":
                    return new DataBase();

                case "ftp":
                    return new FTP(folder);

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
        public static string filePath = null;

        public FTP(string floderName)
        {
            var ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
            filePath = "ftp://" + ftpPath + "/upload/" + floderName + "/";
        }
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

            FtpWebRequest request = null;

            if (filename == null)
            {
                request = FtpWebRequest.Create("ftp://" + ftpPath + "/upload/" + filename) as FtpWebRequest;//私有,一定可連

            }
            request = FtpWebRequest.Create(filePath + filename) as FtpWebRequest;//私有,一定可連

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

    class DataBase : IStorageService
    {
        public void Save(Stream stream, string filename)
        {
            string base64 = Convert.ToBase64String(stream.ReadToEnd());

            StorageServant.Save(filename, base64);
        }

        public byte[] Load(string filename)
        {
            string base64 = StorageServant.Load(filename);

            return Convert.FromBase64String(base64);
        }

        public void Remove(string filename)
        {
            StorageServant.Delete(filename);
        }

        public void Save(string base64, string filename)
        {
            throw new NotImplementedException();
        }
    }


    class LocalStorage : IStorageService
    {
        private readonly HttpServerUtilityBase utility;
        public LocalStorage(HttpServerUtilityBase utility)
        {
            this.utility = utility;
        }

        public void Save(Stream stream, string filename)
        {
            string filePath = ServerPath(filename);
            FileInfo info = new FileInfo(filePath);

            if (!Directory.Exists(info.Directory.FullName))
            {
                Directory.CreateDirectory(info.Directory.FullName);
            }
            using (FileStream file = new FileStream(filePath, FileMode.CreateNew))
            {
                stream.CopyTo(file);
            }
        }

        public byte[] Load(string filename)
        {
            string filePath = ServerPath(filename);

            using (FileStream file = new FileStream(filePath, FileMode.Open))
            {
                return file.ReadToEnd();
            }
        }

        public void Remove(string filename)
        {
            string filePath = ServerPath(filename);

            if (!File.Exists(filePath))
                return;

            File.Delete(filePath);
        }

        private string ServerPath(string filename)
        {
            return utility.MapPath(string.Format("~/Content/upload/{0}", filename));
        }

        public void Save(string base64, string filename)
        {
            throw new NotImplementedException();
        }
    }

    class S3 : IStorageService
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

    class Azure : IStorageService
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