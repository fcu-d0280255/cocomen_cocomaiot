using System;
using System.IO;
using System.Web;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.Member.Entities;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using System.Net;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    public class MascotPhotoService : BaseService<Beacon>, IMascotPhotoService
    {
        private string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
        private string ftpAccount = WebConfigurationManager.AppSettings["FTPaccount"];
        private string ftpPassword = WebConfigurationManager.AppSettings["FTPpassword"];

        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public MascotPhotoService(COCOMA_MEMBER_DBEntities dbModel)
            : base(dbModel)
        {

        }

        /// <summary>
        /// 上傳
        /// </summary>
        /// <param name="file">檔案</param>
        /// <param name="controllerName">系統頁</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        public Result<string> GetUpload(HttpPostedFileBase file, string controllerName, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    string extensionName = Path.GetExtension(file.FileName).ToLower();
                    if (Regex.IsMatch(extensionName, "^[.](jpg|png|jpeg|gif|bmp)$", RegexOptions.IgnoreCase))
                    {
                        Guid fileGuid = Guid.NewGuid();
                        string fileName = fileGuid + extensionName;
                        string sourcePath = "ftp://" + ftpPath + "/upload/" + controllerName + "/" + fileName;

                        MemoryStream target = new MemoryStream();
                        file.InputStream.CopyTo(target);
                        byte[] byteArray = target.ToArray();

                        WebClient wc = new WebClient();
                        wc.Credentials = new NetworkCredential(ftpAccount, ftpPassword);
                        wc.UploadData(sourcePath, byteArray);

                        var data = new MascotPhoto();
                        data.PhotoId = fileGuid;
                        data.FileName = file.FileName;
                        data.ExtensionName = extensionName;
                        data.ControllerName = controllerName;
                        data.ContentType = file.ContentType;
                        data.FileSize = file.ContentLength;
                        data.Sort = 0;
                        data.IsEnabled = true;
                        data.IsPublish = true;
                        data.CreatedBy = userId;
                        data.CreatedDate = DateTime.UtcNow.ToTaipeiTime();
                        data.UpdatedBy = userId;
                        data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

                        DbModel.MascotPhoto.Add(data);
                        DbModel.SaveChanges();

                        result.Success = true;
                        result.Id = data.PhotoId.ToString();
                    }
                }
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 單筆
        /// </summary>
        /// <param name="id">guid編號</param>
        /// <returns></returns>
        public Result<MascotPhotoVm> GetPhoto(Guid id)
        {
            Result<MascotPhotoVm> result = new Result<MascotPhotoVm>(false);
            try
            {
                var vmD = DbModel.MascotPhoto.Find(id);
                if (vmD != null)
                {
                    var data = new MascotPhotoVm();

                    string extensionName = Path.GetExtension(vmD.FileName).ToLower();

                    WebClient wc = new WebClient();
                    string url = "http://" + ftpPath + "/upload/" + vmD.ControllerName + "/" + vmD.PhotoId + extensionName;
                    byte[] byteArray = wc.DownloadData(url);
                    MemoryStream ms = new MemoryStream(byteArray);

                    data.FileStream = ms;
                    data.PhotoId = vmD.PhotoId;
                    data.FileName = vmD.FileName;
                    data.ContentType = vmD.ContentType;

                    result.Success = true;
                    result.Data = data;
                    result.Id = data.PhotoId.ToString();
                }

            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }
    }
}
