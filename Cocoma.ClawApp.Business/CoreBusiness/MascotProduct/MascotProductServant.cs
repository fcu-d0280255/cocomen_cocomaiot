using Binodata.IoT.Library.Extension;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Data.Entity.SqlServer;
using Cocoma.ClawApp.Business.CoreBusiness.MascotProduct.ViewModels;
using AutoMapper;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.Format.DateFormat;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProduct
{
    /// <summary>
    /// 吉祥物內購項目
    /// </summary>
    public class MascotProductServant : IDisposable
    {
        private COCOMA_MEMBER_DBEntities DbModel;
        private Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities iotDbModel;

        private const string AZURE_PICTURE_BASE_URL = "http://pic.cocomen-iot.com/upload/";

        public MascotProductServant()
        {
            initial();
        }

        private void initial()
        {
            DbModel = new COCOMA_MEMBER_DBEntities();
            iotDbModel = new Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities();
        }

        /// <summary>
        /// List
        /// </summary>
        /// <param name="timeZone">user time</param>
        /// <returns></returns>
        public MascotResult<List<MascotProductListVm>> GetList(string timeZone)
        {
            var result = new MascotResult<List<MascotProductListVm>>();

            var data = DbModel.MascotProduct
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.IsEnabled && x.IsPublish && x.PhotoId.HasValue)
                .AsEnumerable()
                .Select(x => new MascotProductListVm()
                {
                    ProductId = x.ProductId,
                    Title = x.Title,
                    PocketAmount = x.PocketAmount,
                    Photo = x.PhotoId.HasValue ? new CodeNameVm()
                    {
                        Code = AZURE_PICTURE_BASE_URL + x.MascotPhoto.ControllerName + "/" + x.PhotoId.Value + x.MascotPhoto.ExtensionName,
                        Name = x.MascotPhoto.FileName
                    } : null,
                    GooglePlayProductId = x.GooglePlayProductId,
                    AppStoreProductId = x.AppStoreProductId,
                    CreatedDate = TimeZoneFactory.GetTimeByZoneInfo(x.CreatedDate, timeZone).Regular()
                });

            result.ResultCode = 0;
            result.ResultMessage = string.Empty;
            result.Valid = true;
            result.Value = data.ToList();

            return result;
        }

        #region IDisposable Support

        private bool disposedValue = false; // 偵測多餘的呼叫

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: 處置受控狀態 (受控物件)。
                }

                DbModel.Dispose();
                DbModel = null;
                // TODO: 釋放非受控資源 (非受控物件) 並覆寫下方的完成項。
                // TODO: 將大型欄位設為 null。

                disposedValue = true;
            }
        }

        // TODO: 僅當上方的 Dispose(bool disposing) 具有會釋放非受控資源的程式碼時，才覆寫完成項。
        ~MascotProductServant()
        {
            // 請勿變更這個程式碼。請將清除程式碼放入上方的 Dispose(bool disposing) 中。
            Dispose(false);
        }

        // 加入這個程式碼的目的在正確實作可處置的模式。
        public void Dispose()
        {
            // 請勿變更這個程式碼。請將清除程式碼放入上方的 Dispose(bool disposing) 中。
            Dispose(true);
            // TODO: 如果上方的完成項已被覆寫，即取消下行的註解狀態。
            GC.SuppressFinalize(this);
        }
        #endregion        
    }
}

public static class SqlFunctions
{
    [DbFunction("CodeFirstDatabaseSchema", "FORMAT")]
    public static String Format(this DateTime value, string format)
    {
        return value.ToString(format);
    }

    [DbFunction("CodeFirstDatabaseSchema", "FORMAT")]
    public static String Format(this DateTime? value, string format)
    {
        return value?.ToString(format);
    }
}
