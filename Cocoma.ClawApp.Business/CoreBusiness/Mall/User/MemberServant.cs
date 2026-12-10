using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Utility;
using Binodata.Web.Common.Services;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.ClawApp.Business.ViewModels.Mall.User;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.User
{
    public class MemberServant : ServantBase<Member.Entities.Member>, IDisposable
    {
        public MemberServant() : this(null)
        { }
        public MemberServant(IUnitOfWork unitofWork) : base(unitofWork)
        { }

        public Optional<bool> IsExist(string member_id)
        {
            return logger.TryCatch(() =>
            {
                var query = this.dataAccess.QueryByCondition(m => m.Account.Equals(member_id));

                return Optional<bool>.Ok(query.Any());
            });
        }

        public Optional<bool> IsValid(string member_id)
        {
            return logger.TryCatch(() =>
            {
                var query = this.dataAccess.QueryByCondition(m => m.Account.Equals(member_id));   // TODO: Status 0 : 普通會員 1 : 進階會員

                return Optional<bool>.Ok(query.Any());
            });
        }

        public Optional<Models.Member> TokenLogin(TokenLoginRequest request)
        {
            return logger.TryCatch(() =>
            {
                Models.Member member;

                if (string.IsNullOrEmpty(request.Phone))
                    return Optional<Models.Member>.Error("phone header empty");
                if (string.IsNullOrEmpty(request.Token))
                    return Optional<Models.Member>.Error("token header empty");

#if !DEBUG
                var result = JwtWebService.VerifyToken(request.Phone, request.Token);
                if (!result)
                    return Optional<Models.Member>.Error("Token verification error");
#endif

                var validation_result = this.IsValid(request.Phone);
                if (!validation_result || !validation_result.Value)
                    return Optional<Models.Member>.Error(string.Format("User: {0} is invalid", request.Phone));

                var member_result = this.GetMemberWithProfile(request.Phone, (int)(MemberProfileCategoryEnum.CurrencyPocket | MemberProfileCategoryEnum.BallPocket));
                if (!member_result)
                    return Optional<Models.Member>.Error(string.Format("User: {0} is invalid", request.Phone));

                member = member_result.Value;

                return Optional<Models.Member>.Ok(member);
            });
        }

        public Optional<Models.Member> GetMemberWithProfile(string member_id, int profile_category)
        {
            return logger.TryCatch(() =>
            {
                Member.Entities.Member member_entity;
                Models.Member member;

                member_entity = this.dataAccess.QueryByCondition(m => m.Account == member_id)
                                               .FirstOrDefault();
                member = AutoMapperInstance.ConvertModel<Member.Entities.Member, Models.Member>(member_entity);
                if ((profile_category & (int)MemberProfileCategoryEnum.CurrencyPocket) > 0)
                    member.Profile.CurrencyPocket.Items = AutoMapperInstance.ConvertListModel<MemberPocket, MemberCurrencyPocketItem>(member_entity.MemberPocket.ToList());
                if ((profile_category & (int)MemberProfileCategoryEnum.BallPocket) > 0)
                    member.Profile.BallPocket.Items = AutoMapperInstance.ConvertListModel<BallPocket, MemberBallPocketItem>(member_entity.BallPocket.ToList());
                return Optional<Models.Member>.Ok(member);
            });
        }

        internal Optional<Models.Member> UpdateWithoutValidation(Models.Member member)
        {
            return Optional<Models.Member>.Ok(member);
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
