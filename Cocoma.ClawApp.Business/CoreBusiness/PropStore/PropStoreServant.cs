using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using AutoMapper;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.Format.DateFormat;
using Binodata.IoT.Library.Extension;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.Common.Web;
using Cocoma.ClawApp.Business.ViewModels.Web;
using Cocoma.ClawApp.Business.CoreBusiness.PropStore.ViewModels;

namespace Cocoma.ClawApp.Business.CoreBusiness.PropStore
{
    /// <summary>
    /// 商城道具管理
    /// </summary>
    public class PropStoreServant : IDisposable
    {
        private COCOMA_MEMBER_DBEntities DbModel;
        private Binodata.IoT.Cocoma.Entities.EF.BINODATA_IOT_COCOMAEntities iotDbModel;

        private const string AZURE_PICTURE_BASE_URL = "http://pic.cocomen-iot.com/upload/";

        public PropStoreServant()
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
        /// <returns></returns>
        public MascotResult<List<PropStoreListVm>> GetList()
        {
            var result = new MascotResult<List<PropStoreListVm>>();

            var data = DbModel.PropStore
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.IsEnabled && x.IsPublish && x.PhotoId.HasValue)
                .Select(x => new PropStoreListVm()
                {
                    PropId = x.PropId,
                    Name = x.Name,
                    Photo = x.PhotoId.HasValue ? new CodeNameVm()
                    {
                        Code = AZURE_PICTURE_BASE_URL + x.MascotPhoto.ControllerName + "/" + x.PhotoId.Value + x.MascotPhoto.ExtensionName,
                        Name = x.MascotPhoto.FileName
                    } : null,
                    Description = x.Description,
                    CurrencyValue = x.CurrencyValue,
                    ContributionValue = x.ContributionValue,
                    HpValue = x.HpValue,
                    ExpValue = x.ExpValue
                });

            result.ResultCode = 0;
            result.ResultMessage = string.Empty;
            result.Valid = true;
            result.Value = data.ToList();

            return result;
        }

        /// <summary>
        /// 購買商城道具清單記錄列表
        /// </summary>
        /// <param name="memberId">會員編號</param>
        /// <param name="query">分頁參數</param>
        /// <returns></returns>
        public MascotResult<PageResult<PropStoreLogListVm>> GetLogList(long memberId, QueryVm query)
        {
            var result = new MascotResult<PageResult<PropStoreLogListVm>>();

            var propStoreData = DbModel.PropStore.Include(x => x.MascotPhoto).ToList();

            var data = DbModel.PropStoreLog
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.MemberId == memberId && x.IsEnabled)
                .AsEnumerable()
                .Select(x => new PropStoreLogListVm()
                {
                    LogId = x.LogId,
                    MemberId = x.MemberId,
                    MemberAccount = x.MemberAccount,
                    MemberName = x.MemberName,
                    PropId = x.PropId,
                    PropName = x.PropName,
                    PropPhoto = propStoreData.Where(ps => ps.PropId == x.PropId && ps.PhotoId.HasValue).Select(ps => new CodeNameVm()
                    {
                        Code = AZURE_PICTURE_BASE_URL + ps.MascotPhoto.ControllerName + "/" + ps.PhotoId.Value + ps.MascotPhoto.ExtensionName,
                        Name = ps.MascotPhoto.FileName
                    }).FirstOrDefault(),
                    Count = x.Count,
                    CurrencyValue = x.CurrencyValue,
                    TotalCurrency = x.TotalCurrency,
                    CreatedDate = x.CreatedDate.ToString("yyyyMMddHHmm")
                });

            result.ResultCode = 0;
            result.ResultMessage = string.Empty;
            result.Valid = true;
            result.Value = QueryHelper.ToPageResult(data.AsQueryable(), query);

            return result;
        }

        /// <summary>
        /// 會員商城道具
        /// </summary>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        public MascotResult<List<PropStoreMemberVm>> GetMemberPropStoreList(long memberId)
        {
            var result = new MascotResult<List<PropStoreMemberVm>>();

            var data = GetMemberPropStoreAllList(memberId);

            result.ResultCode = 0;
            result.ResultMessage = string.Empty;
            result.Valid = true;
            result.Value = data.ToList();

            return result;
        }

        /// <summary>
        /// 訂單成立
        /// </summary>
        /// <param name="vmD">參數</param>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        public MascotResult<PropStoreResultVm> GetCreateSave(PropStoreCreateVm vmD, long memberId)
        {
            var result = new MascotResult<PropStoreResultVm>();
            try
            {
                // 會員資料
                var member = DbModel.Member.FirstOrDefault(m => m.MemberId == memberId);
                if (member == null)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "查無目前使用者";
                    return result;
                }

                // 購買的數量
                if (vmD.Amount <= 0)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "購買數量錯誤";
                    return result;
                }

                // 商城道具
                var propStore = DbModel.PropStore.Where(x => x.IsEnabled && x.IsPublish && x.PropId == vmD.PropId).FirstOrDefault();
                if (propStore == null)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "查無此商品";
                    return result;
                }

                // 會員目前次數
                int[] intArray = new int[] { 1, 2, 4 };
                var memberPocket = DbModel.MemberPocket.Where(x => x.MemberId == memberId && x.Amount > 0 && intArray.Contains(x.CurrencyId)).ToList();
                if (memberPocket == null && memberPocket.FirstOrDefault() == null)
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "次數不足";
                    return result;
                }

                // 檢查次數是否足夠：系統贈送(1)→購買取得(2)→內購取得(4)
                if (checkMemberPocketAmount(vmD, propStore, memberPocket, memberId)) 
                {
                    // 扣除次數：系統贈送(1)→購買取得(2)→內購取得(4)
                    updateMemerPocketAmount(vmD, propStore, memberPocket, memberId);

                    // 更新會員商品道具
                    updateMemberPropStore(vmD, member);

                    // 建立訂單紀錄
                    var data = new PropStoreLog();
                    data.LogId = Guid.NewGuid();
                    data.MemberId = memberId;
                    data.MemberAccount = member.Account;
                    data.MemberName = member.Name;
                    data.PropId = vmD.PropId;
                    data.PropName = propStore.Name;
                    data.Count = vmD.Amount;
                    data.CurrencyValue = propStore.CurrencyValue;
                    data.TotalCurrency = propStore.CurrencyValue * vmD.Amount;
                    data.CreatedBy = member.Name;
                    data.CreatedDate = DateTime.Now.ToTaipeiTime();
                    data.UpdatedBy = member.Name;
                    data.UpdatedDate = DateTime.Now.ToTaipeiTime();
                    data.IsEnabled = true;

                    member.MemberMarkDetail.DepositRecordRemind = true;

                    DbModel.PropStoreLog.Add(data);
                    DbModel.SaveChanges();

                    result.Value = new PropStoreResultVm()
                    {
                        GameCount = GetMemberPocket(memberId),
                        MemberPropStore = GetMemberPropStoreAllList(memberId)
                    };
                    
                    result.Valid = true;
                    result.ResultCode = 0;
                    result.ResultMessage = "訂單已成立";
                }
                else
                {
                    result.Valid = false;
                    result.ResultCode = -1;
                    result.ResultMessage = "次數不足";
                    return result;
                }
            }
            catch (Exception e)
            {
                result.Valid = false;
                result.ResultCode = -1;
                result.ResultMessage = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 取得會員資料
        /// </summary>
        /// <param name="phone">phone</param>
        /// <returns></returns>
        public Member.Entities.Member GetMemberByAccount(string phone)
        {
            return DbModel.Member.FirstOrDefault(m => m.Account == phone);
        }

        #region 共用

        /// <summary>
        /// 取得會員次數
        /// </summary>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        private int GetMemberPocket(long memberId)
        {
            int[] intArray = new int[] { 1, 2, 4 };
            return DbModel.MemberPocket.Where(x => x.MemberId == memberId && intArray.Contains(x.CurrencyId)).Sum(x => x.Amount);
        }

        /// <summary>
        /// 會員商城道具
        /// </summary>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        private IQueryable<PropStoreMemberVm> GetMemberPropStoreAllList(long memberId)
        {
            var data = DbModel.MemberPropStore
               .AsNoTracking()
               .Include(x => x.PropStore)
               .OrderByDescending(x => x.UpdatedDate)
               .Where(x => x.IsEnabled && x.IsPublish && x.MemberId == memberId && x.Amount > 0)
               .Select(x => new PropStoreMemberVm()
               {
                   PropId = x.PropId,
                   Name = x.PropStore.Name,
                   Photo = x.PropStore.PhotoId.HasValue ? new CodeNameVm()
                   {
                       Code = AZURE_PICTURE_BASE_URL + x.PropStore.MascotPhoto.ControllerName + "/" + x.PropStore.PhotoId.Value + x.PropStore.MascotPhoto.ExtensionName,
                       Name = x.PropStore.MascotPhoto.FileName
                   } : null,
                   Description = x.PropStore.Description,
                   CurrencyValue = x.PropStore.CurrencyValue,
                   ContributionValue = x.PropStore.ContributionValue,
                   HpValue = x.PropStore.HpValue,
                   ExpValue = x.PropStore.ExpValue,
                   Amount = x.Amount
               });

            return data;
        }

        /// <summary>
        /// 檢查次數是否足夠：系統贈送(1)→購買取得(2)→內購取得(4)
        /// </summary>
        /// <param name="vmD">model</param>
        /// <param name="propStore">商城道具</param>
        /// <param name="memberPocket">會員次數</param>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        private bool checkMemberPocketAmount(PropStoreCreateVm vmD, Member.Entities.PropStore propStore, List<MemberPocket> memberPocket, long memberId)
        {
            int[] intArray = new int[] { 1, 2, 4 };
            int pocketAmount = memberPocket.Sum(x => x.Amount);
            int propStoreAmount = propStore.CurrencyValue * vmD.Amount;
            if (pocketAmount == 0 || propStoreAmount == 0)
            {
                return false;
            }
            return pocketAmount >= propStoreAmount;
        }

        /// <summary>
        /// 扣除次數：系統贈送(1)→購買取得(2)→內購取得(4)
        /// </summary>
        /// <param name="vmD">model</param>
        /// <param name="propStore">商城道具</param>
        /// <param name="memberPocket">會員次數</param>
        /// <param name="memberId">會員編號</param>
        /// <returns></returns>
        private void updateMemerPocketAmount(PropStoreCreateVm vmD, Member.Entities.PropStore propStore, List<MemberPocket> memberPocket, long memberId)
        {
            int propStoreAmount = propStore.CurrencyValue * vmD.Amount;
            foreach (var item in memberPocket)
            {
                if (propStoreAmount > 0)
                {
                    int amount = item.Amount;
                    if (item.Amount >= propStoreAmount)
                    {
                        item.Amount -= propStoreAmount;
                    }
                    else
                    {
                        item.Amount = 0;
                    }
                    propStoreAmount -= amount;
                }
            }
        }

        /// <summary>
        /// 更新會員商城道具管理
        /// </summary>
        /// <param name="vmD">參數</param>
        /// <param name="member">會員管理</param>
        private void updateMemberPropStore(PropStoreCreateVm vmD, Member.Entities.Member member)
        {
            var memebrPropStore = DbModel.MemberPropStore.Where(x => x.MemberId == member.MemberId && x.PropId == vmD.PropId).FirstOrDefault();
            if (memebrPropStore != null)
            {
                memebrPropStore.Amount += vmD.Amount;
                memebrPropStore.UpdatedBy = member.Name;
                memebrPropStore.UpdatedDate = DateTime.Now.ToTaipeiTime();
            } else
            {
                var data = new MemberPropStore();
                data.StoreId = Guid.NewGuid();
                data.MemberId = member.MemberId;
                data.PropId = vmD.PropId;
                data.Amount = vmD.Amount;
                data.CreatedBy = member.Name;
                data.CreatedDate = DateTime.Now.ToTaipeiTime();
                data.UpdatedBy = member.Name;
                data.UpdatedDate = DateTime.Now.ToTaipeiTime();
                data.IsEnabled = true;
                data.IsPublish = true;

                DbModel.MemberPropStore.Add(data);
            }
        }

        #endregion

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
        ~PropStoreServant()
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
