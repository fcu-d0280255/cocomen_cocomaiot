using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness.ViewModels;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness
{
    public class BingoManagementServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<BingoSubject> dataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;
        private static string timeZone = null;

        public BingoManagementServant()
        {
            InitDataAccess();
        }
        public BingoManagementServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<BingoSubject>(unitofWork);
        }

        public Optional<bool> BallNumDuplicate(BingoManagementCreateViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                bool result = false;

                int[] BallList = new int[9];

                BallList[0] = vm.FirstBallNumber;
                BallList[1] = vm.SecondBallNumber;
                BallList[2] = vm.ThirdBallNumber;
                BallList[3] = vm.FourthBallNumber;
                BallList[4] = vm.FifthBallNumber;
                BallList[5] = vm.SixthBallNumber;
                BallList[6] = vm.SeventhBallNumber;
                BallList[7] = vm.EighthBallNumber;
                BallList[8] = vm.NinthBallNumber;

                int[] BallUniqueList = BallList.Distinct().ToArray();

                if (BallList.Length != BallUniqueList.Length)
                {
                    result = true;
                }

                return Optional<bool>.Ok(result);
            });
        }

        public Optional<List<BingoManagementIndexViewModel>> List()
        {
            return logger.TryCatch(() =>
            {
                IQueryable<BingoSubject> query = dataAccess.QueryByCondition(x => true).OrderByDescending(x => x.CreateDateTime);

                List<BingoManagementIndexViewModel> vm = new List<BingoManagementIndexViewModel>();

                if (query != null)
                {
                    vm = AutoMapperInstance.ConvertList<BingoSubject, BingoManagementIndexViewModel>(query, (dbm, vms) =>
                    {
                        string[] BingoSubjectValue = dbm.Value.Split(',');
                        int[] BingoSplitValue = Array.ConvertAll(BingoSubjectValue, x => Int32.Parse(x));

                        vms.FirstBallNumber = BingoSplitValue[0];
                        vms.SecondBallNumber = BingoSplitValue[1];
                        vms.ThirdBallNumber = BingoSplitValue[2];
                        vms.FourthBallNumber = BingoSplitValue[3];
                        vms.FifthBallNumber = BingoSplitValue[4];
                        vms.SixthBallNumber = BingoSplitValue[5];
                        vms.SeventhBallNumber = BingoSplitValue[6];
                        vms.EighthBallNumber = BingoSplitValue[7];
                        vms.NinthBallNumber = BingoSplitValue[8];

                        vms.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vms.CreateDateTime, timeZone);
                    });
                }

                return Optional<List<BingoManagementIndexViewModel>>.Ok(vm);
            });
        }

        public Optional<string> Delete(Guid GUID)
        {
            return logger.Transaction(() =>
            {
                BingoSubject bingoSubject = dataAccess.QueryByCondition(x => x.GUID == GUID).Single();

                dataAccess.Delete(bingoSubject);

                return Optional<string>.Ok("record has been affected");
            });
        }


        public Optional<string> BingoActive(Guid GUID)
        {
            return logger.Transaction(() =>
            {
                BingoSubject bingoSubject = dataAccess.QueryByCondition(x => x.GUID == GUID).Single();
                bingoSubject.Active = true;
                dataAccess.Update(bingoSubject);

                var NoActiveSubject = dataAccess.QueryByCondition(x => x.GUID != GUID).ToList();

                foreach (var item in NoActiveSubject)
                {

                    item.Active = false;
                }

                dataAccess.Update(NoActiveSubject);

                return Optional<string>.Ok("record has been affected");
            });
        }

        public Optional<string> Create(BingoManagementCreateViewModel vm)
        {
            return logger.Transaction(() =>
            {
                string bingoString = vm.FirstBallNumber + "," + vm.SecondBallNumber + "," + vm.ThirdBallNumber + ","
                                   + vm.FourthBallNumber + "," + vm.FifthBallNumber + "," + vm.SixthBallNumber + ","
                                   + vm.SeventhBallNumber + "," + vm.EighthBallNumber + "," + vm.NinthBallNumber;

                BingoSubject bingoSubject = new BingoSubject();

                bingoSubject.GUID = Guid.NewGuid();
                bingoSubject.Value = bingoString;
                bingoSubject.Active = false;
                bingoSubject.CreateDateTime = DateTime.UtcNow;

                dataAccess.Add(bingoSubject);

                return Optional<string>.Ok("Data has been inserted.");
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
