using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Cocoma.ClawApp.Business.CoreBusiness.RecordLogBusiness.ViewModels;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.RecordLogBusiness
{
    public class RecordLogServant : IDisposable
    {
        private UserInfo user = null;
        private string account = null;
        private COCOMA_MEMBER_DBEntities DbModel;

        public RecordLogServant()
        {
            initial();
        }
        public RecordLogServant(UserInfo userInfo)
        {
            user = userInfo;
            initial();
        }
        public RecordLogServant(string cellphone)
        {
            account = cellphone;
            initial();
        }

        private void initial()
        {
            DbModel = new COCOMA_MEMBER_DBEntities();
        }

        public void InsertReceiptVerifierLog(InsertReceiptVerifierLogViewModel vm)
        {
            DbModel.ReceiptVerifierLog.Add(new ReceiptVerifierLog
            {
                Title = vm.Title,
                Description = vm.Description,
                Comment = vm.Comment,
                Status = vm.Status,
                CreateDateTime = DateTime.UtcNow
            });
            DbModel.SaveChanges();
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
        ~RecordLogServant()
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

