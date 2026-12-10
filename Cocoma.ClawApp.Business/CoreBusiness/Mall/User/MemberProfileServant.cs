using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.Models;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.User
{
    public class MemberProfileServant : ServantBase, IDisposable
    {
        protected GenericDataAccess<MemberPocket> memberPocketDataAccess = null;
        protected GenericDataAccess<BallPocket> ballPocketDataAccess = null;

        public MemberProfileServant() : this(null)
        { }
        public MemberProfileServant(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.memberPocketDataAccess = new GenericDataAccess<MemberPocket>(this.unitOfWork);
            this.ballPocketDataAccess = new GenericDataAccess<BallPocket>(this.unitOfWork);
        }

        public Optional<MemberBallPocket> GetBallPocket(string member_id)
        {
            return logger.TryCatch(() =>
            {
                MemberBallPocket pocket;
                var pockets = this.ballPocketDataAccess.QueryByCondition(m => m.MemberId.ToString() == member_id)
                                                         .ToList();

                pocket = new MemberBallPocket();
                pocket.Items = AutoMapperInstance.ConvertListModel<BallPocket, MemberBallPocketItem>(pockets);

                return Optional<MemberBallPocket>.Ok(pocket);
            });
        }

        public Optional<MemberCurrencyPocket> GetCurrencyPocket(string member_id)
        {
            return logger.TryCatch(() =>
            {
                MemberCurrencyPocket pocket;
                var pockets = this.memberPocketDataAccess.QueryByCondition(m => m.MemberId.ToString() == member_id)
                                                         .ToList();

                pocket = new MemberCurrencyPocket();
                pocket.Items = AutoMapperInstance.ConvertListModel<Member.Entities.MemberPocket, MemberCurrencyPocketItem>(pockets);

                return Optional<MemberCurrencyPocket>.Ok(pocket);
            });
        }

        internal Optional<Models.Member> UpdatePocketWithoutValidation(Models.Member member)
        {
            // 取得設計不良的垃圾ID
            var real_member_id = MemberRecord.First(m => m.Account == member.Id).MemberId;
            var pockets = this.memberPocketDataAccess.QueryByCondition(m => m.MemberId == real_member_id)
                                                     .ToList();
            foreach (var pocket in member.Profile.CurrencyPocket.Items)
            {
                var target = pockets.Where(m => m.PocketId.ToString() == pocket.Id && m.CurrencyId == (int)pocket.Category)
                                    .FirstOrDefault();
                if (target == null)
                    continue;

                target.Amount = pocket.Amount;
            }

            this.memberPocketDataAccess.Update(pockets);

            return Optional<Models.Member>.Ok(member);
        }

        public void Dispose()
        {
            this.memberPocketDataAccess.Dispose();
        }
    }
}
