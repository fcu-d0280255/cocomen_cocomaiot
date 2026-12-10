using System;
using System.Linq;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using System.Transactions;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.Model;
using System.Web.Configuration;
using Binodata.IoT.Library.Helper;
using NLog;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Utility;
using Binodata.Libary.Utility;

namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness
{
    /// <summary>
    /// 獎品 商業邏輯服務
    /// </summary>
    public class PrizeCommonServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private IUnitOfWork unitofWork = null;
        private GenericDataAccess<Prize> dataAccess = null;
        private GenericDataAccess<PrizeRule> PrizeRuledataAccess = null;
        private GenericDataAccess<Picture> PicturedataAccess = null;
        private static string ftpPath = WebConfigurationManager.AppSettings["FTPpath"];
        private static string fileUrl = null;
        private static string timeZone = null;
        private UserInfo user = null;

        public PrizeCommonServant()
        {
            InitDataAccess();
            fileUrl = "http://" + ftpPath + "/upload/Prize/";
        }

        public PrizeCommonServant(UserInfo userInfo)
        {
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
            InitDataAccess();
            fileUrl = "http://" + ftpPath + "/upload/Prize/";
        }

        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Prize>(unitofWork);
            PrizeRuledataAccess = new GenericDataAccess<PrizeRule>(unitofWork);
            PicturedataAccess = new GenericDataAccess<Picture>(unitofWork);
        }

        /// <summary>
        /// 獎品列表
        /// </summary>
        /// <param name="ruleType">遊戲規則類型</param>
        /// <returns></returns>
        public Optional<List<IndexViewModel>> Index(int ruleType)
        {
            return logger.Transaction(() =>
            {

                //PrizeConnectPrizeExtraInfo();

                IQueryable<Prize> query = dataAccess.QueryByCondition(x => x.PrizeRule.RuleTypeId == ruleType).OrderBy(x => x.Id);
                List<IndexViewModel> vm = new List<IndexViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<Prize, IndexViewModel>(query, (dbm, vms) =>
                    {
                        vms.Id = dbm.Id;
                        vms.GUID = dbm.GUID;
                        vms.PrizeRuleType = dbm.PrizeRule.RuleTypeId.Value;
                        vms.PrizeRuleCondition = dbm.PrizeRule.Condition;
                        vms.Title = dbm.Title;
                        vms.Name = dbm.Name;
                        vms.Inventory = dbm.Inventory;
                        vms.Attribute = dbm.AttributeId;
                        vms.AttributeName = dbm.PrizeAttribute.AttributeName;
                        vms.Publish = dbm.Publish;
                        vms.IsBig = dbm.IsBig;
                        vms.ShippingType = dbm.ShippingType;
                        vms.KeepDays = dbm.KeepDays;
                        GetPrizePic(dbm, vms);
                    });
                }

                return Optional<List<IndexViewModel>>.Ok(vm);

            });
        }

        public Optional<List<ManageIndexRespondViewModel>> ManageIndex()
        {
            return logger.Transaction(() =>
            {
                var vm = new List<ManageIndexRespondViewModel>();
                var query = dataAccess.QueryByCondition(p => p.PrizeRule.PrizeRuleType.TypeName != "單球" && p.PrizeRule.PrizeRuleType.TypeName != "樂透");
                vm = AutoMapperInstance.ConvertList<Prize, ManageIndexRespondViewModel>(query, (dbm, vms) =>
                  {
                      vms.PrizeRuleString = dbm.PrizeRule.PrizeRuleType.TypeName;
                      if (dbm.PrizeRule.PrizeRuleType.TypeName == "晶幣商城")
                          vms.ExtraCoinCost = dbm.MallPrizeExtension.ExtraFee;
                  });
                return Optional<List<ManageIndexRespondViewModel>>.Ok(vm);
            });
        }
        private void GetPrizePic(Prize dbm, IndexViewModel vms)
        {
            Picture picture = PicturedataAccess.QueryByCondition(x => x.PrizeId == dbm.Id).FirstOrDefault();

            if (picture != null)
            {
                var url = fileUrl + picture.FileName;
                vms.ThumbName = picture.FileName;
                vms.ThumbUrl = url;
            }
        }

        /// <summary>
        /// 獎品規則列表
        /// </summary>
        /// <param name="ruleType">遊戲規則類型</param>
        /// <returns></returns>
        public Optional<List<PrizeResultModel>> GetRuleList(int ruleType)
        {
            return logger.Transaction(() =>
            {
                IQueryable<PrizeRule> query = PrizeRuledataAccess.QueryByCondition(x => x.RuleTypeId == ruleType);

                List<PrizeResultModel> vm = new List<PrizeResultModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<PrizeRule, PrizeResultModel>(query, (dbm, vms) =>
                    {
                        vms.ConditionValue = dbm.Condition;
                        vms.RuleId = dbm.PrizeRuleId;
                    });
                }

                return Optional<List<PrizeResultModel>>.Ok(vm);

            });
        }

        public Optional<List<PrizeBasicViewModel>> PublishIndex()
        {
            return logger.Transaction(() =>
            {
                IQueryable<Prize> query = dataAccess.QueryByCondition(x => x.Publish == true);

                List<PrizeBasicViewModel> vm = new List<PrizeBasicViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertModel<List<Prize>, List<PrizeBasicViewModel>>(query.ToList());
                }

                return Optional<List<PrizeBasicViewModel>>.Ok(vm);

            });
        }

        public List<PrizeBasicViewModel> ProbabilityTypeIndex()
        {
            return PrizeRecord.Find<PrizeBasicViewModel>(m => false);
        }

        /// <summary>
        /// 獎品細節資料
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        public Optional<DetailsViewModel> Details(Guid guid)
        {
            return logger.Transaction(() =>
            {
                Prize query = dataAccess.QueryByCondition(x => x.GUID == guid).Single();

                var vm = AutoMapperInstance.ConvertModel<Prize, DetailsViewModel>(query);

                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime, timeZone);

                if (vm.UpdateDateTime != null)
                {
                    vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
                }

                vm.PrizeRuleCondition = query.PrizeRule.Condition;
                vm.Photos = query.Picture.Select(m => new Photo { Id = m.Id, FileName = m.FileName, Src = fileUrl + m.FileName }).ToList();
                
                return Optional<DetailsViewModel>.Ok(vm);

            });
        }

        /// <summary>
        /// 新增獎品
        /// </summary>
        /// <param name="vm"></param>
        public Optional<string> Create(CreateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                vm.IsBig = vm.PrizeClass != 0;
                Prize prize = AutoMapperInstance.ConvertModel<CreateViewModel, Prize>(vm);
                dataAccess.Add(prize);

                if (vm.ThumbList != null)
                {
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.PrizeId = prize.Id);
                }

                return Optional<string>.Ok("Prize has been inserted");

            });
        }

        /// <summary>
        /// 驗證獎項是否重複
        /// </summary>
        /// <param name="Title">獎項</param>
        /// <returns></returns>
        public VOptional<bool> HasPrizeTitle(string Title)
        {
            var location = dataAccess.QueryByCondition(m => m.Title == Title).SingleOrDefault();
            bool result = (location == null ? true : false);

            return VOptional<bool>.Ok(result);
        }

        /// <summary>
        /// 驗證獎品名稱是否重複
        /// </summary>
        /// <param name="Name">獎品名稱</param>
        /// <returns></returns>
        public VOptional<bool> HasPrizeName(string Name)
        {
            var location = dataAccess.QueryByCondition(m => m.Name == Name).SingleOrDefault();
            bool result = (location == null ? true : false);

            return VOptional<bool>.Ok(result);
        }

        /// <summary>
        /// 取得 獎品修改資料
        /// </summary>
        /// <param name="GUID"></param>
        /// <returns></returns>
        public Optional<EditViewModel> Edit(Guid guid)
        {
            return logger.Transaction(() =>
            {
                Prize prize = dataAccess.QueryByCondition(x => x.GUID == guid).Single();

                var vm = AutoMapperInstance.ConvertModel<Prize, EditViewModel>(prize);

                vm.PrizeRuleCondition = prize.PrizeRule.Condition;
                vm.Photos = prize.Picture.Select(m => new Photo { Id = m.Id, FileName = m.FileName, Src = fileUrl + m.FileName }).ToList();
                
                return Optional<EditViewModel>.Ok(vm);
            });
        }

        public Optional<ManageEditRespondViewModel> ManageEdit(Guid guid)
        {
            return logger.Transaction(() =>
            {
                var vm = new ManageEditRespondViewModel();
                var prize = dataAccess.QueryByCondition(p => p.GUID == guid).FirstOrDefault();

                vm = AutoMapperInstance.ConvertModel<Prize, ManageEditRespondViewModel>(prize);
                vm.PrizeRuleString = prize.PrizeRule.PrizeRuleType.TypeName;
                
                return Optional<ManageEditRespondViewModel>.Ok(vm);
            });
        }

        /// <summary>
        /// 修改一筆獎品資料
        /// </summary>
        /// <param name="vm"></param>
        public Optional<string> Update(UpdateViewModel vm)
        {
            return logger.Transaction<string>(() =>
            {
                //vm.IsBig = vm.PrizeClass != 0;
                Prize prize = dataAccess.QueryByCondition(x => x.GUID == vm.GUID).Single();
                prize.Title = vm.Title;
                prize.Name = vm.Name;
                prize.Description = vm.Description;
                prize.Inventory = vm.Inventory;
                prize.IsBig = vm.IsBig;
                prize.ShippingType = vm.ShippingType;
                prize.KeepDays = vm.KeepDays;

                dataAccess.Update(prize);

                long prizeId = prize.Id;
                if (vm.ThumbList != null)
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.PrizeId = prizeId);

                return Optional<string>.Ok("Prize has been updated");
            });
        }

        public Optional<string> ManageUpdate(ManageUpdateRequestViewModel vm)
        {
            return logger.Transaction(() =>
            {
                var prize = dataAccess.QueryByCondition(p => p.GUID == vm.GUID).FirstOrDefault();
                prize.ExtraCoinCost = vm.ExtraCoinCost;
                prize.RecycleDeposit = vm.RecycleDeposit;
                prize.RecycleCoin = vm.RecycleCoin;
                prize.RecycleStatus = vm.RecycleStatus;
                dataAccess.Update(prize);

                return Optional<string>.Ok("");
            });
        }
        /// <summary>
        /// 變動獎品上下架
        /// </summary>
        /// <param name="GUID"></param>
        public Optional<string> TooglePublish(Guid GUID)
        {
            return logger.Transaction<string>(() =>
            {
                Prize prize = dataAccess.QueryByCondition(x => x.GUID == GUID).Single();
                prize.Publish = !prize.Publish;
                dataAccess.Update(prize);

                return Optional<string>.Ok("Prize has been updated status");
            });
        }

        /// <summary>
        /// 刪除獎品資料
        /// </summary>
        /// <param name="GUID"></param>
        public Optional<string> Delete(Guid GUID)
        {
            return logger.Transaction<string>(() =>
            {
                Prize prize = dataAccess.QueryByCondition(x => x.GUID == GUID).Single();
                dataAccess.Delete(prize);

                return Optional<string>.Ok("Prize has been deleted");
            });
        }

        public Optional<string> BingoUpdate(UpdateViewModel vm, int PrizeRuleId)
        {
            return logger.Transaction<string>(() =>
            {
                //vm.IsBig = vm.PrizeClass != 0;

                Prize prize = dataAccess.QueryByCondition(x => x.GUID == vm.GUID).Single();
                prize.Title = vm.Title;
                prize.PrizeRuleId = PrizeRuleId;
                prize.Name = vm.Name;
                prize.Description = vm.Description;
                prize.Inventory = vm.Inventory;
                prize.IsBig = vm.IsBig;
                prize.ShippingType = vm.ShippingType;
                prize.KeepDays = vm.KeepDays;
                dataAccess.Update(prize);

                long prizeId = prize.Id;
                if (vm.ThumbList != null)
                    PhotoRecord.Update(m => vm.ThumbList.Contains(m.Id), entity => entity.PrizeId = prizeId);

                return Optional<string>.Ok("Prize has been updated");
            });
        }


        public void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
        }
    }
}
