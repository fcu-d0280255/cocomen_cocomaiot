using Binodata.IoT.Cocoma.Entities.EF;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotDay;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    /// <summary>
    /// 入店觸發機率與每日獲得次數設定
    /// </summary>
    public class MascotDayService : BaseService<MascotDay>, IMascotDayService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbModel</param>
        /// <param name="iotDbModel">iotDbModel</param>
        public MascotDayService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel) : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<MascotDayListVm> GetList(SearchVm search)
        {
            var data = DbModel.MascotDay.AsNoTracking().Where(x => x.IsEnabled).OrderByDescending(x => x.CreatedDate).Select(x => x);
            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                data = data.Where(x => x.Name.Contains(search.KeyWord));
            }

            var pageData = data.Select(x => new MascotDayListVm()
            {
                DayId = x.DayId,
                Name = x.Name,
                DayNumber = x.DayNumber,
                DayRate = x.DayRate,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate,
                IsPublish = x.IsPublish
            }).ToList();

            var query = QueryHelper.Sorting(pageData.AsQueryable(), search.Sorting, search.SortingDesc);
            return QueryHelper.ToPageResult(query, search);
        }

        /// <summary>
        /// create-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="account">Account</param>
        /// <returns></returns>
        public Result<string> GetCreateSave(MascotDayDetailVm vmD, string account)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = new MascotDay
                {
                    DayId = Guid.NewGuid(),
                    Name = vmD.Name,
                    DayNumber = vmD.DayNumber,
                    DayRate = vmD.DayRate,
                    CreatedBy = account,
                    CreatedDate = DateTime.UtcNow.ToTaipeiTime(),
                    UpdatedBy = account,
                    UpdatedDate = DateTime.UtcNow.ToTaipeiTime(),
                    IsPublish = vmD.IsPublish,
                    IsEnabled = true
                };

                DbModel.MascotDay.Add(data);
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = data.DayId.ToString();
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// detail
        /// </summary>
        /// <param name="id">day id</param>
        /// <returns></returns>
        public MascotDayDetailVm GetDetail(Guid id)
        {
            var data = DbModel.MascotDay.Where(x => x.DayId == id).FirstOrDefault();
            if(data != null)
            {
                var pageData = new MascotDayDetailVm()
                {
                    DayId = data.DayId,
                    Name = data.Name,
                    DayNumber = data.DayNumber,
                    DayRate = data.DayRate,
                    CreatedBy = data.CreatedBy,
                    CreatedDate = data.CreatedDate,
                    UpdatedBy = data.UpdatedBy,
                    UpdatedDate = data.UpdatedDate,
                    IsPublish = data.IsPublish
                };
                return pageData;
            }
            return null;
        }

        /// <summary>
        /// edit-save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="account">Account</param>
        /// <returns></returns>
        public Result<string> GetEditSave(MascotDayDetailVm vmD, string account)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = DbModel.MascotDay.Where(x => x.DayId == vmD.DayId).FirstOrDefault();
                if(data != null)
                {
                    data.Name = vmD.Name;
                    data.DayNumber = vmD.DayNumber;
                    data.DayRate = vmD.DayRate;
                    data.UpdatedBy = account;
                    data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                    data.IsPublish = vmD.IsPublish;

                    DbModel.SaveChanges();

                    result.Id = data.DayId.ToString();
                    result.Success = true;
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
