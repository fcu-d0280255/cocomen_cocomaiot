using Binodata.IoT.Cocoma.Entities.EF;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.Prize;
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
    /// 贈品資料 Service
    /// </summary>
    public class PrizeService : BaseService<Prize>, IPrizeService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbModel</param>
        /// <param name="iotDbModel">iotDbModel</param>
        public PrizeService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel) : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">贈品編號 GUID</param>
        /// <returns>贈品資料 Detail</returns>
        public PrizeDetailVm GetDetail(Guid id)
        {
            var pictureData = DbModel.Picture.AsNoTracking().Select(x => x);

            var virtualPrizeData = DbModel.VirtualPrize.AsNoTracking().Where(x => x.GUID == id).FirstOrDefault();
            if(virtualPrizeData != null)
            {
                var resultData = new PrizeDetailVm
                {
                    GUID = virtualPrizeData.GUID,
                    Name = virtualPrizeData.Name,
                    Inventory = virtualPrizeData.Inventory,
                    FileNameList = pictureData.Where(x => x.PrizeId == virtualPrizeData.Id).Select(x => x.FileName).ToList()
                };
                return resultData;
            }
            else
            {
                var prizeData = DbModel.Prize.AsNoTracking().Where(x => x.GUID == id).FirstOrDefault();
                if(prizeData != null)
                {
                    var resultData = new PrizeDetailVm
                    {
                        GUID = prizeData.GUID,
                        Name = prizeData.Name,
                        Inventory = prizeData.Inventory,
                        FileNameList = pictureData.Where(x => x.PrizeId == prizeData.Id).Select(x => x.FileName).ToList()
                    };
                    return resultData;
                }
            }
            return null;
        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<PrizeListVm> GetList(SearchVm search)
        {
            var virtualPrizeData = DbModel.VirtualPrize.AsNoTracking().Select(x => x);
            var prizeData = DbModel.Prize.AsNoTracking().Select(x => x);

            List<PrizeListVm> resultData = new List<PrizeListVm>();
            foreach(var item in virtualPrizeData)
            {
                resultData.Add(new PrizeListVm
                {
                    GUID = item.GUID,
                    Name = item.Name
                });
            }
            foreach(var item in prizeData)
            {
                resultData.Add(new PrizeListVm {
                    GUID = item.GUID,
                    Name = item.Name
                });
            }

            var query = QueryHelper.Sorting(resultData.AsQueryable(), search.Sorting, search.SortingDesc);
            return QueryHelper.ToPageResult(query, search);
        }
    }
}
