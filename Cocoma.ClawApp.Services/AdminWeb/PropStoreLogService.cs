using Binodata.IoT.Cocoma.Entities.EF;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStoreLog;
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
    public class PropStoreLogService : BaseService<PropStoreLog>, IPropStoreLogService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public PropStoreLogService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
            : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// list
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<PropStoreLogVm> GetList(PropStoreLogSearchVm search)
        {
            var data = DbModel.PropStoreLog
                .AsNoTracking()
                .OrderByDescending(x => x.MemberId)
                .Where(x => x.IsEnabled)
                .Select(x => new PropStoreLogVm
                {
                    MemberId = x.MemberId,
                    MemberAccount = x.MemberAccount,
                    MemberName = x.MemberName,
                    PropName = x.PropName,
                    Count = x.Count,
                    CurrencyValueTotal = x.TotalCurrency,
                    CreateDate = x.CreatedDate
                });

            // search PropStoreLog data
            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                data = data.Where(x => x.MemberId.ToString().Contains(search.KeyWord)
                                    || x.MemberAccount.Contains(search.KeyWord)
                                    || x.MemberName.Contains(search.KeyWord)
                                    || x.PropName.Contains(search.KeyWord)
                                    );
            }
            // search OrderDate
            if (search.StartOrderDate != null)
            {
                data = data.Where(x => x.CreateDate >= search.StartOrderDate);
            }
            // search OrderDate
            if (search.EndOrderDate != null)
            {
                data = data.Where(x => x.CreateDate <= search.EndOrderDate);
            }

            /*
            var memberData = data.GroupBy(x => new { x.MemberId, x.PropId }, x => new
            {
                x.MemberAccount,
                x.MemberName,
                x.PropName,
                x.CurrencyValue,
                x.CreateDate
            });

            var propStoreLogVmList = new List<PropStoreLogVm>();
            foreach (var member in memberData)
            {
                var memberAccount = member.First().MemberAccount;
                var memberName = member.First().MemberName;
                var propName = member.First().PropName;
                var count = member.Count();
                var currencyValueTotal = 0;
                var createDate = DateTime.MinValue;

                foreach (var purchase in member)
                {
                    currencyValueTotal += purchase.CurrencyValue;

                    if (purchase.CreateDate > createDate)
                    {
                        createDate = purchase.CreateDate;
                    }
                }

                propStoreLogVmList.Add(new PropStoreLogVm
                {
                    MemberId = member.Key.MemberId,
                    MemberAccount = memberAccount,
                    MemberName = memberName,
                    PropName = propName,
                    Count = count,
                    CurrencyValueTotal = currencyValueTotal,
                    CreateDate = createDate
                });
            }
            */

            // sorting
            var result = QueryHelper.Sorting(data.AsQueryable(), search.Sorting, search.SortingDesc);

            // page result
            return QueryHelper.ToPageResult(result, search);
        }
    }
}
