using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize
{
    public class PrizeExchangeServant : ServantBase, IDisposable
    {
        private GenericDataAccess<MallPrizeExtension> mallPrizeExtensionDataAccess = null;
        private GenericDataAccess<Member.Entities.Prize> prizeDataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeRecordDataAccess = null;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
        static internal List<MallPrizeOrderRecord> Records = new List<MallPrizeOrderRecord>()
        {
            new MallPrizeOrderRecord()
            {
                Id = "0558dfa2-db76-4e1c-9c88-d320562f6715",
                PrizeId = "1",
                Status = ExchangeStatusEnum.Arrival,
                ReceivingWay = ReceivingWayEnum.SelfPickUp
            },
            new MallPrizeOrderRecord()
            {
                Id = "b64e9d7c-83f2-48d7-a95b-16ab45247404",
                PrizeId = "2",
                Status = ExchangeStatusEnum.Prepareing,
                ReceivingWay = ReceivingWayEnum.Shipping
            }
        };
#endif

        static PrizeExchangeServant()
        {
            if (!VirtualExchangeRecordTypeCodeRecord.Any(m => m.Id == (int)VirtualExchangeRecordTypeCode.Mall))
            {
                VirtualExchangeRecordTypeCodeRecord.Create(new VirtualExchangeType() {
                    Id = (int)VirtualExchangeRecordTypeCode.Mall,
                    TypeName = VirtualExchangeRecordTypeCode.Mall.ToDescription()
                });
            }
        }

        public PrizeExchangeServant() : this(null)
        { }
        public PrizeExchangeServant(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.mallPrizeExtensionDataAccess = new GenericDataAccess<MallPrizeExtension>(this.unitOfWork);
            this.prizeDataAccess = new GenericDataAccess<Member.Entities.Prize>(this.unitOfWork);
            this.exchangeRecordDataAccess = new GenericDataAccess<ExchangeRecord>(this.unitOfWork);
        }

        internal Optional<MallPrizeOrderRecord> Create(PrizeExchangeRequest request, Models.Prize prize, Models.Member creator)
        {
            MallPrizeOrderRecord record;

            record = AutoMapperInstance.ConvertModel<PrizeExchangeRequest, MallPrizeOrderRecord>(request);
            record.Prize = prize;
            record.UserId = creator.Id;
            record.Status = ExchangeStatusEnum.Prepareing;
            record.DueDate = DateTime.UtcNow.AddDays(((MallPrize)prize).ExpirationDays);
            record.CreateTime = DateTime.UtcNow;

            return this._Create(record);
        }
        
        public Optional<MallPrizeOrderRecord> SelfPickUp(PrizeSelfPickUpRequest request, Models.Member owner)
        {
            return logger.Transaction(() =>
            {
                Optional<MallPrizeOrderRecord> result;
                MallPrizeOrderRecord record;

                result = this.DetailBy(request.RecordId, owner);
                if (!result)
                    return Optional<MallPrizeOrderRecord>.Error("error");

                record = result.Value;
                if (record.Status != ExchangeStatusEnum.Prepareing &&
                    record.Status != ExchangeStatusEnum.PickUpYouself)
                    return Optional<MallPrizeOrderRecord>.Error("error");
                record.Status = ExchangeStatusEnum.Arrival;
                record.ModifyTime = DateTime.UtcNow;
                
                return this._Update(record);
            });
        }

        public Optional<MallPrizeOrderRecord> Shipping(PrizeShippingRequest request, Models.Member owner)
        {
            return logger.Transaction(() =>
            {
                Optional<MallPrizeOrderRecord> result;
                MallPrizeOrderRecord record;

                result = this.DetailBy(request.RecordId, owner);
                if (!result)
                    return Optional<MallPrizeOrderRecord>.Error("error");

                record = result.Value;
                if (record.Status != ExchangeStatusEnum.Prepareing)
                    return Optional<MallPrizeOrderRecord>.Error("error");
                record.ShippingInfo = AutoMapperInstance.ConvertModel<ShippingRequest, Models.Shipping>(request.ShippingInfo, record.ShippingInfo);
                record.ModifyTime = DateTime.UtcNow;

                return this._Update(record);
            });
        }

        public Optional<MallPrizeOrderRecord> DetailBy(string Id, Models.Member owner)
        {
            MallPrizeOrderRecord record;
            bool is_valid;
            Optional<MallPrize> result;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            record = PrizeExchangeServant.Records.Where(m => m.Id == Id)
                                                 .FirstOrDefault();
#endif

#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var record_entity = this.exchangeRecordDataAccess.QueryByCondition(m => m.GUID.ToString() == Id).FirstOrDefault();
            record = AutoMapperInstance.ConvertModel<ExchangeRecord, MallPrizeOrderRecord>(record_entity);
            if (record_entity != null)
            {
                record.PrizeId = record_entity.Prize.Id.ToString();
            }
#endif

            if (record == null)
                return Optional<MallPrizeOrderRecord>.Error(Models.Error.ErrorCode.DataNotFound.ToString(), (int)Models.Error.ErrorCode.DataNotFound);
            using (PrizeServant servant = new PrizeServant())
            {
                is_valid = true;
                result = servant.DetailBy(record.PrizeId, is_valid);
                if (!result)
                    return Optional<MallPrizeOrderRecord>.Error(Models.Error.ErrorCode.DataNotFound.ToString(), (int)Models.Error.ErrorCode.DataNotFound);
                record.Prize = result.Value;
            }

            return Optional<MallPrizeOrderRecord>.Ok(record);
        }

        public Optional<List<MallPrizeOrderRecord>> ListBy(Models.Member owner)
        {
            return this.ListBy(owner, new List<ExchangeStatusEnum>());
        }

        public Optional<List<MallPrizeOrderRecord>> ListBy(Models.Member owner, List<ExchangeStatusEnum> status)
        {
            return logger.TryCatch(() =>
            {
                List<MallPrizeOrderRecord> records;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
                var memory_query = PrizeExchangeServant.Records.Join(PrizeServant.Prizes, m => m.PrizeId, n => n.Id, (m, n) => new { Record = m, Prize = n });

                if (owner != null)
                {

                }

                if (status != null && status.Count > 0)
                {
                    memory_query = memory_query.Where(m => status.Contains(m.Record.Status));
                }

                var temp = memory_query.ToList();
                temp.ForEach(m => m.Record.Prize = m.Prize);
                records = temp.Select(m => m.Record)
                              .ToList();
#endif

#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
                var prize_query = this.exchangeRecordDataAccess.QueryByCondition(m => true)
                                                               .Join(this.prizeDataAccess.QueryByCondition(m => true),
                                                                     m => m.PrizeId,
                                                                     n => n.Id,
                                                                     (m, n) => new { Record = m, Prize = n })
                                                               .Join(this.mallPrizeExtensionDataAccess.QueryByCondition(m => true),
                                                                     m => m.Prize.Id,
                                                                     n => n.Id,
                                                                     (m, n) => new { m.Record, m.Prize, Extension = n });
                if (owner != null)
                {

                }

                if (status != null && status.Count > 0)
                {
                    prize_query = prize_query.Where(m => status.Contains((ExchangeStatusEnum)m.Record.Status));
                }

                var prize_record = prize_query.ToList();
                prize_record.ForEach(m => {
                    m.Record.Prize = m.Prize;
                    m.Prize.MallPrizeExtension = m.Extension;
                });
                records = AutoMapperInstance.ConvertListModel<ExchangeRecord, MallPrizeOrderRecord>(prize_record.Select(m => m.Record).ToList());
#endif

                return Optional<List<MallPrizeOrderRecord>>.Ok(records);
            });
        }

        public Optional<List<MallPrizeOrderRecord>> ListActiveBy(Models.Member owner)
        {
            return this.ListBy(owner, new List<ExchangeStatusEnum>() {
                        ExchangeStatusEnum.Cancel, ExchangeStatusEnum.DataError,
                        ExchangeStatusEnum.PickUpYouself, ExchangeStatusEnum.Prepareing,
                        ExchangeStatusEnum.Reject, ExchangeStatusEnum.Shippping
            });
        }

        public Optional<List<MallPrizeOrderRecord>> ListHistoryBy(Models.Member owner)
        {
            return this.ListBy(owner, new List<ExchangeStatusEnum>() { ExchangeStatusEnum.Overtime, ExchangeStatusEnum.Arrival });
        }

        internal Optional<MallPrizeOrderRecord> _Create(MallPrizeOrderRecord record)
        {
#if DEBUG || (ALPHA_TEST &&　MEMORY_DATABASE)
            PrizeExchangeServant.Records.Add(record);
#endif

#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            ExchangeRecord exchange_record_entity;

            exchange_record_entity = AutoMapperInstance.ConvertModel<MallPrizeOrderRecord, ExchangeRecord>(record);
            exchange_record_entity.Prize = this.prizeDataAccess.QueryByCondition(m => m.Id.ToString() == record.PrizeId).FirstOrDefault();
            if (exchange_record_entity.Prize == null)
                exchange_record_entity.Prize = AutoMapperInstance.ConvertModel<MallPrize, Member.Entities.Prize>((MallPrize)record.Prize);

            this.exchangeRecordDataAccess.Add(exchange_record_entity);
#endif

            return Optional<MallPrizeOrderRecord>.Ok(record);
        }

        internal Optional<MallPrizeOrderRecord> _Update(MallPrizeOrderRecord record)
        {
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            ExchangeRecord exchange_record_entity;

            exchange_record_entity = this.exchangeRecordDataAccess.QueryByCondition(m => m.GUID.ToString() == record.Id).FirstOrDefault();
            exchange_record_entity = AutoMapperInstance.ConvertModel<MallPrizeOrderRecord, ExchangeRecord>(record, exchange_record_entity);
            if (exchange_record_entity.Prize.Id.ToString() != record.Prize.Id)
            {
                exchange_record_entity.Prize = AutoMapperInstance.ConvertModel<MallPrize, Member.Entities.Prize>((MallPrize)record.Prize);
            }

            this.exchangeRecordDataAccess.Update(exchange_record_entity);
#endif

            return Optional<MallPrizeOrderRecord>.Ok(record);
        }

        public void Dispose()
        {
            this.mallPrizeExtensionDataAccess.Dispose();
            this.prizeDataAccess.Dispose();
            this.exchangeRecordDataAccess.Dispose();
        }
    }
}
