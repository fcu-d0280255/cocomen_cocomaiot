using Binodata.ClawDevice.Management.Business.CoreBusiness.Services;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Helper;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness
{
    public class MemberBallPocketServant
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private string account = null;
        private Member.Entities.Member member = null;
        private GenericDataAccess<BallPocket> pocketDataAccess = null;
        private GenericDataAccess<BallPocketLog> logDataAccess = null;
        private IUnitOfWork unitofWork = null;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="cellphone">使用者手機</param>
        public MemberBallPocketServant(string cellphone)
        {
            account = cellphone;
            InitDataAccess();
        }

        /// <summary>
        /// 初始化資料存取
        /// </summary>
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            pocketDataAccess = new GenericDataAccess<BallPocket>(unitofWork);
            logDataAccess = new GenericDataAccess<BallPocketLog>(unitofWork);

            var memberAddressdataAccess = new GenericDataAccess<MemberAddress>(unitofWork);
            var memberdataAccess = new GenericDataAccess<Member.Entities.Member>(unitofWork);

            member = memberdataAccess.QueryByCondition(x => x.Account == account).Single();
        }

        public Optional<string> IncreaseBall(long ballId, int IncreaseAmount)
        {
            return logger.TryCatch(() =>
            {
                BallPocket pocket = member.BallPocket.Where(x => x.Ball_Id == ballId).FirstOrDefault();
                pocket.Amount += IncreaseAmount;
                pocket.UpdateDateTime = DateTime.UtcNow;
                pocketDataAccess.Update(pocket);

                BallPocketLog pocketLog = new BallPocketLog
                {
                    MemberId = member.MemberId,
                    BallNumber = pocket.Ball.BallNumber,
                    IncreaseAmount = IncreaseAmount,
                    DecreaseAmount = 0,
                    CreateDateTime = DateTime.UtcNow
                };
                logDataAccess.Add(pocketLog);

                return Optional<string>.Ok("success");
            });
        }

        public Optional<string> DecreaseBall(long ballId)
        {
            return logger.TryCatch(() =>
            {
                BallPocket pocket = member.BallPocket.Where(x => x.Ball_Id == ballId).FirstOrDefault();
                pocket.Amount -= 1;
                pocket.UpdateDateTime = DateTime.UtcNow;
                pocketDataAccess.Update(pocket);
                logDataAccess.Add(new BallPocketLog
                {
                    MemberId = member.MemberId,
                    BallNumber = pocket.Ball.BallNumber,
                    IncreaseAmount = 0,
                    DecreaseAmount = 1,
                    CreateDateTime = DateTime.UtcNow
                });

                return Optional<string>.Ok("success");
            });
        }
    }
}
