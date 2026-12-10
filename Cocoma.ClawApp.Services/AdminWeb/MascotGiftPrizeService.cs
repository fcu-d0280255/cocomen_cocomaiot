using Binodata.IoT.Cocoma.Entities.EF;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotGiftPrize;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Configuration;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    /// <summary>
    /// 隨機贈品管理 Service
    /// </summary>
    public class MascotGiftPrizeService : BaseService<MascotGiftPrize>, IMascotGiftPrizeService
    {
        private readonly string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
        private readonly string ftpAccount = WebConfigurationManager.AppSettings["FTPaccount"];
        private readonly string ftpPassword = WebConfigurationManager.AppSettings["FTPpassword"];

        private Logger logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbModel</param>
        /// <param name="iotDbModel">iotDbModel</param>
        public MascotGiftPrizeService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel) : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// 建立虛擬獎項
        /// </summary>
        /// <param name="vmD"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public Result<string> GetVirtualCreateSave(MascotGiftVirtualPrizeDetailVm vmD, string account)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var virtualPrizeData = new VirtualPrize
                {
                    GUID = Guid.NewGuid(),
                    PrizeRuleId = 10025,
                    Title = "互動獎勵",
                    Name = vmD.Name,
                    Description = vmD.Name,
                    Inventory = vmD.Inventory,
                    AttributeId = 1,
                    ClientGUID = vmD.ClientGUID,
                    IsAudit = true,
                    KeepDays = vmD.KeepDays,
                    ShippingType = vmD.ShippingType,
                    DueDateTime = vmD.DueDateTime,
                    Publish = vmD.IsPublish,
                    CreateDateTime = DateTime.UtcNow.ToTaipeiTime(),
                    UpdateDateTime = DateTime.UtcNow.ToTaipeiTime()
                };
                var mascotGiftPrizeData = new MascotGiftPrize()
                {
                    GiftPrizeId = Guid.NewGuid(),
                    PrizeGuid = virtualPrizeData.GUID,
                    GiftRate = vmD.GiftRate,
                    PhotoId = vmD.PhotoId,
                    IsPublish = vmD.IsPublish,
                    IsEnabled = true,
                    IsVirtual = true,
                    CreatedBy = account,
                    CreatedDate = DateTime.UtcNow.ToTaipeiTime(),
                    UpdatedBy = account,
                    UpdatedDate = DateTime.UtcNow.ToTaipeiTime()
                };

                DbModel.VirtualPrize.Add(virtualPrizeData);
                DbModel.MascotGiftPrize.Add(mascotGiftPrizeData);
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = mascotGiftPrizeData.GiftPrizeId.ToString();
            }
            catch (Exception e)
            {
                result.Message = e.Message;
                logger.Error(e);
            }
            return result;
        }

        /// <summary>
        /// 建立實體獎項
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="account">User Account</param>
        /// <returns></returns>
        public Result<string> GetCreateSave(MascotGiftPrizeDetailVm vmD, string account)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var prizeData = new Prize()
                {
                    GUID = Guid.NewGuid(),
                    PrizeRuleId = 10025,
                    Title = "互動獎勵",
                    Name = vmD.Name,
                    Description = vmD.Name,
                    Inventory = vmD.Inventory,
                    AttributeId = 0,
                    Publish = vmD.IsPublish,
                    KeepDays = vmD.KeepDays,
                    ShippingType = vmD.ShippingType,
                    CreateDateTime = DateTime.UtcNow.ToTaipeiTime(),
                    UpdateDateTime = DateTime.UtcNow.ToTaipeiTime()
                };
                var mascotGiftPrizeData = new MascotGiftPrize()
                {
                    GiftPrizeId = Guid.NewGuid(),
                    PrizeGuid = prizeData.GUID,
                    GiftRate = vmD.GiftRate,
                    PhotoId = vmD.PhotoId,
                    IsPublish = vmD.IsPublish,
                    IsEnabled = true,
                    IsVirtual = false,
                    CreatedBy = account,
                    CreatedDate = DateTime.UtcNow.ToTaipeiTime(),
                    UpdatedBy = account,
                    UpdatedDate = DateTime.UtcNow.ToTaipeiTime()
                };

                DbModel.Prize.Add(prizeData);
                DbModel.MascotGiftPrize.Add(mascotGiftPrizeData);
                //throw new Exception("test");
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = mascotGiftPrizeData.GiftPrizeId.ToString();
            }
            catch (Exception e)
            {
                var msg = e.Message;
                var parent = e;
                while(parent.InnerException != null)
                {
                    msg += "------" + parent.InnerException.Message;
                    parent = parent.InnerException;
                }
                result.Message = msg;
                logger.Error(e);
            }
            return result;
        }

        /// <summary>
        /// 虛擬獎的 detail
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MascotGiftVirtualPrizeDetailVm GetVirtualDetail(Guid id)
        {
            return DbModel.MascotGiftPrize.Where(x => x.GiftPrizeId == id).Join(DbModel.VirtualPrize, x => x.PrizeGuid, y => y.GUID,
                (a, b) => new MascotGiftVirtualPrizeDetailVm
                {
                    GiftPrizeId = a.GiftPrizeId,
                    GiftRate = a.GiftRate,
                    PhotoId = a.PhotoId,
                    Name = b.Name,
                    Inventory = b.Inventory,
                    KeepDays = b.KeepDays,
                    ShippingType = b.ShippingType,
                    IsPublish = a.IsPublish,
                    ClientGUID = b.ClientGUID,
                    DueDateTime = b.DueDateTime,
                    CreatedBy = a.CreatedBy,
                    CreatedDate = a.CreatedDate,
                    UpdatedBy = a.UpdatedBy,
                    UpdatedDate = a.UpdatedDate
                }).FirstOrDefault();
        }

        /// <summary>
        /// 實體獎的 detail
        /// </summary>
        /// <param name="id">MascotGiftPrize id</param>
        /// <returns></returns>
        public MascotGiftPrizeDetailVm GetDetail(Guid id)
        {
            return DbModel.MascotGiftPrize.Where(x => x.GiftPrizeId == id).Join(DbModel.Prize, x => x.PrizeGuid, y => y.GUID,
                (a, b) => new MascotGiftPrizeDetailVm
                {
                    GiftPrizeId = a.GiftPrizeId,
                    GiftRate = a.GiftRate,
                    PhotoId = a.PhotoId,
                    Name = b.Name,
                    Inventory = b.Inventory,
                    KeepDays = b.KeepDays,
                    ShippingType = b.ShippingType,
                    IsPublish = a.IsPublish,
                    CreatedBy = a.CreatedBy,
                    CreatedDate = a.CreatedDate,
                    UpdatedBy = a.UpdatedBy,
                    UpdatedDate = a.UpdatedDate
                }).FirstOrDefault();
        }

        /// <summary>
        /// 編輯 虛擬獎項
        /// </summary>
        /// <param name="vmD"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public Result<string> GetVirtualEditSave(MascotGiftVirtualPrizeDetailVm vmD, string account)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var giftPrizeData = DbModel.MascotGiftPrize.Where(x => x.GiftPrizeId == vmD.GiftPrizeId).FirstOrDefault();
                if(giftPrizeData != null)
                {
                    var virtualPrizeData = DbModel.VirtualPrize.Where(x => x.GUID == giftPrizeData.PrizeGuid).FirstOrDefault();
                    if (virtualPrizeData != null)
                    {
                        virtualPrizeData.Name = vmD.Name;
                        virtualPrizeData.Description = vmD.Name;
                        virtualPrizeData.Inventory = vmD.Inventory;
                        virtualPrizeData.Publish = vmD.IsPublish;
                        virtualPrizeData.ClientGUID = vmD.ClientGUID;
                        virtualPrizeData.KeepDays = vmD.KeepDays;
                        virtualPrizeData.ShippingType = vmD.ShippingType;
                        virtualPrizeData.DueDateTime = vmD.DueDateTime;
                        virtualPrizeData.UpdateDateTime = DateTime.UtcNow.ToTaipeiTime();

                        giftPrizeData.GiftRate = vmD.GiftRate;
                        giftPrizeData.PhotoId = vmD.PhotoId;
                        giftPrizeData.IsPublish = vmD.IsPublish;
                        giftPrizeData.UpdatedBy = account;
                        giftPrizeData.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

                        DbModel.SaveChanges();

                        result.Id = giftPrizeData.GiftPrizeId.ToString();
                        result.Success = true;
                    }
                }
            }
            catch (Exception e)
            {
                result.Message = e.Message;
                logger.Error(e);
            }
            return result;
        }

        /// <summary>
        /// 編輯 實體獎項
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="account">Account</param>
        /// <returns></returns>
        public Result<string> GetEditSave(MascotGiftPrizeDetailVm vmD, string account)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var mascotGiftPrizeData = DbModel.MascotGiftPrize.Where(x => x.GiftPrizeId == vmD.GiftPrizeId).FirstOrDefault();
                if (mascotGiftPrizeData != null)
                {
                    var prizeData = DbModel.Prize.Where(x => x.GUID == mascotGiftPrizeData.PrizeGuid).FirstOrDefault();
                    if (prizeData != null)
                    {
                        prizeData.Name = vmD.Name;
                        prizeData.Description = vmD.Name;
                        prizeData.Inventory = vmD.Inventory;
                        prizeData.Publish = vmD.IsPublish;
                        prizeData.KeepDays = vmD.KeepDays;
                        prizeData.ShippingType = vmD.ShippingType;
                        prizeData.UpdateDateTime = DateTime.UtcNow.ToTaipeiTime();

                        mascotGiftPrizeData.GiftRate = vmD.GiftRate;
                        mascotGiftPrizeData.PhotoId = vmD.PhotoId;
                        mascotGiftPrizeData.IsPublish = vmD.IsPublish;
                        mascotGiftPrizeData.UpdatedBy = account;
                        mascotGiftPrizeData.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();

                        DbModel.SaveChanges();

                        result.Id = mascotGiftPrizeData.GiftPrizeId.ToString();
                        result.Success = true;
                    }
                }
            }
            catch (Exception e)
            {
                result.Message = e.Message;
                logger.Error(e);
            }
            return result;
        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<MascotGiftPrizeListVm> GetList(SearchVm search)
        {
            var mascotGiftPrizePageData = MergePrizeList();

            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                mascotGiftPrizePageData = mascotGiftPrizePageData.FindAll(x => x.Name.Contains(search.KeyWord) || (x.ClientName != null && x.ClientName.Contains(search.KeyWord)));
            }

            var query = QueryHelper.Sorting(mascotGiftPrizePageData.AsQueryable(), search.Sorting, search.SortingDesc);
            return QueryHelper.ToPageResult(query, search);
        }

        /// <summary>
        /// 取得目前機率總合
        /// </summary>
        /// <returns></returns>
        public int GetGiftRateAmount()
        {
            var mascotGiftPrizePageData = MergePrizeList();
            return mascotGiftPrizePageData.Where(x => x.IsPublish).Select(x => x.GiftRate).Sum();
        }

        /// <summary>
        /// 取得 MascotGiftPrize 和 Prize, VirtualPrize 的 JOIN
        /// </summary>
        /// <returns></returns>
        private List<MascotGiftPrizeListVm> MergePrizeList()
        {
            var mascotGiftPrizeData = DbModel.MascotGiftPrize.Where(x => x.IsEnabled).Join(DbModel.Prize, x => x.PrizeGuid, y => y.GUID,
                (a, b) => new MascotGiftPrizeListVm
                {
                    GiftPrizeId = a.GiftPrizeId,
                    GiftRate = a.GiftRate,
                    PhotoId = a.PhotoId,
                    Name = b.Name,
                    Inventory = b.Inventory,
                    IsPublish = a.IsPublish,
                    IsVirtual = false
                }).ToList();
            var mascotVirtualPrizeData = DbModel.MascotGiftPrize.Where(x => x.IsEnabled).Join(DbModel.VirtualPrize, x => x.PrizeGuid, y => y.GUID,
                (a, b) => new
                {
                    a.GiftPrizeId,
                    a.GiftRate,
                    a.PhotoId,
                    b.Name,
                    b.Inventory,
                    a.IsPublish,
                    b.ClientGUID,
                }).GroupJoin(DbModel.Client, x => x.ClientGUID, y => y.ClientGUID,
                (a, b) => new { GiftPrize = a, Client = b })
                .SelectMany(xy => xy.Client.DefaultIfEmpty(), (x, y) => new MascotGiftPrizeListVm
                {
                    GiftPrizeId = x.GiftPrize.GiftPrizeId,
                    GiftRate = x.GiftPrize.GiftRate,
                    Name = x.GiftPrize.Name,
                    PhotoId = x.GiftPrize.PhotoId,
                    Inventory = x.GiftPrize.Inventory,
                    IsPublish = x.GiftPrize.IsPublish,
                    IsVirtual = true,
                    ClientName = y.Name
                }).ToList();

            mascotGiftPrizeData.AddRange(mascotVirtualPrizeData);
            return mascotGiftPrizeData;
        }
    }
}
