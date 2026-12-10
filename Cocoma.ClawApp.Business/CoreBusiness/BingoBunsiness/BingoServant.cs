using AutoMapper;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness.Model;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness
{
    public class BingoServant
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private GenericDataAccess<BingoSubject> bingoDataAccess = null;
        private IUnitOfWork unitofWork = null;

        /// <summary>
        /// 建構子
        /// </summary>
        public BingoServant()
        {
            InitDataAccess();
        }

        /// <summary>
        /// 初始化資料存取
        /// </summary>
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            bingoDataAccess = new GenericDataAccess<BingoSubject>(unitofWork);
        }

        /// <summary>
        /// 新增新的九宮格
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        public Optional<string> Create(Guid guid)
        {
            return logger.Transaction<string>(() =>
            {
                BingoSubject bingo = new BingoSubject();

                bingo.Value = BingoFactory.Generator();
                bingo.GUID = guid;
                bingo.CreateDateTime = DateTime.UtcNow;

                bingoDataAccess.Add(bingo);

                return Optional<string>.Ok("Bingo has been Generatored.");
            });
        }

        /// <summary>
        /// 計算賓果結果
        /// </summary>
        /// <param name="userBall">使用者擁有的賓果球</param>
        /// <returns></returns>
        public Optional<BingoModel> TrailBingo(int[] userBall, int[] selectedBall)
        {
            return logger.TryCatch(() =>
            {
                BingoModel resultModel = new BingoModel();

                BingoSubject bingoSubject = bingoDataAccess.QueryByCondition(x => x.Active == true).OrderByDescending(x => x.CreateDateTime).FirstOrDefault();

                string[] dbBall = bingoSubject.Value.Split(',');
                resultModel.Bingo = Array.ConvertAll(dbBall, x => Int32.Parse(x));
                resultModel.SelectedBall = BingoFactory.SetSelectedBall(resultModel.Bingo, userBall);

                List<int[]> lineList = BingoFactory.GetBingoRule(resultModel.Bingo);

                int lineCount = 0;
                foreach (var item in lineList)
                {
                    if (selectedBall.Intersect(item).Count() == 3)
                    {
                        lineCount += 1;
                    }
                }
                resultModel.BingoResult = lineCount;

                return Optional<BingoModel>.Ok(resultModel);
            });
        }
    }
}
