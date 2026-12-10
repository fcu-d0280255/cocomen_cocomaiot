using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Catalog;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness;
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
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize
{
    public class PrizeServant : ServantBase, IDisposable
    {
        private static object key = new object();
        private GenericDataAccess<Member.Entities.Prize> prizeDataAccess = null;
        private GenericDataAccess<MallPrizeExtension> mallPrizeExtensionDataAccess = null;
        private GenericDataAccess<Client> clientDataAccess = null;
        private GenericDataAccess<Member.Entities.Member> memberDataAccess = null;
        private GenericDataAccess<ShoppingMallExchangeLog> shoppingMallExchangeLogDataAccess = null;
        private GenericDataAccess<ExchangeRecord> exchangeRecordDataAccess = null;

        static long DefaultPrizeRuleId = 0;
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
        static internal List<MallPrize> Prizes = new List<MallPrize>() {
            new MallPrize() { Id = (1024 * 1024 + 1).ToString(), Name = "AAA", Description = "AAA", Inventory = 10, Price = 100, ExtraFee = 0, IsVoucher = true, IsPublic = true, RestrictedReceivingWay = ReceivingWayEnum.All, CreateTime = DateTime.UtcNow },
            new MallPrize() { Id = (1024 * 1024 + 2).ToString(), Name = "BBB", Description = "BBB", Inventory = 20, Price = 200, ExtraFee = 0, IsVoucher = false, IsPublic = true, CreateTime = DateTime.UtcNow },
            new MallPrize() { Id = (1024 * 1024 + 3).ToString(), Name = "CCC", Description = "CCC", Inventory = 30, Price = 300, ExtraFee = 0, IsVoucher = true, IsPublic = false, CreateTime = DateTime.UtcNow },
            new MallPrize() { Id = (1024 * 1024 + 4).ToString(), Name = "DDD", Description = "DDD", Inventory = 40, Price = 400, ExtraFee = 0, IsVoucher = false, IsPublic = false, CreateTime = DateTime.UtcNow },
            new MallPrize() { Id = (1024 * 1024 + 5).ToString(), Name = "EEE", Description = "EEE", Inventory = 50, Price = 100, ExtraFee = 50, IsVoucher = true, IsPublic = true, RestrictedReceivingWay = ReceivingWayEnum.All, CreateTime = DateTime.UtcNow },
            new MallPrize() { Id = (1024 * 1024 + 6).ToString(), Name = "FFF", Description = "FFF", Inventory = 60, Price = 200, ExtraFee = 10, IsVoucher = false, IsPublic = true, CreateTime = DateTime.UtcNow },
        };
#endif
        static PrizeServant()
        {
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            if (!PrizeRuleTypeRecord.Any(m => m.PrizeRuleTypeId == (int)PrizeRuleTypeCode.Mall))
            {
                PrizeRuleTypeRecord.Create(new PrizeRuleType()
                {
                    PrizeRuleTypeId = (int)PrizeRuleTypeCode.Mall,
                    TypeName = PrizeRuleTypeCode.Mall.ToDescription()
                });
            }
            PrizeRule rule;
            if (!PrizeRuleRecord.Any(m => m.RuleTypeId == (int)PrizeRuleTypeCode.Mall))
            {
                rule = PrizeRuleRecord.Create(new PrizeRule()
                {
                    RuleTypeId = (int)PrizeRuleTypeCode.Mall,
                    Condition = PrizeRuleTypeCode.Mall.ToDescription()
                });
            }
            else
            {
                rule = PrizeRuleRecord.First(m => m.RuleTypeId == (int)PrizeRuleTypeCode.Mall);
            }
            DefaultPrizeRuleId = rule.PrizeRuleId;
#endif

            // Test Data
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            using (PrizeServant prize_servant = new PrizeServant())
            {
                foreach (var prize in Prizes)
                {
                    // 超垃圾設計
                    var exists = PrizeRecord.Any(m => m.Name == prize.Name);
                    if (exists)
                        continue;

                    prize_servant._Create(prize);
                }
            }

            List<Models.Mall.MallCatalog> catalogs;
            using (CatalogServant catalog_servant = new CatalogServant())
            {
                var catalog_result = catalog_servant.List();
                catalogs = catalog_result ? catalog_result.Value : new List<Models.Mall.MallCatalog>();
            }
            Random random = new Random((int)DateTime.Now.Ticks);
            using (PrizeCatalogRelationshipServant relation_servant = new PrizeCatalogRelationshipServant())
            {
                foreach (var prize in Prizes)
                {
                    if (catalogs.Count == 0)
                        continue;

                    var number = random.Next(catalogs.Count);
                    var catalog = catalogs[number];

                    var relationship_result = relation_servant.IsExisted(catalog.Id, prize.Id);
                    if (!relationship_result || relationship_result.Value)
                        continue;

                    prize.Catalogs.Add(catalog);
                    relation_servant._Create(new MallPrizeCatalogRelationship()
                    {
                        CatalogId = catalog.Id,
                        PrizeId = prize.Id
                    });
                }
            }
#endif
        }

        public PrizeServant() : this(null)
        { }
        public PrizeServant(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.prizeDataAccess = new GenericDataAccess<Member.Entities.Prize>(this.unitOfWork);
            this.mallPrizeExtensionDataAccess = new GenericDataAccess<MallPrizeExtension>(this.unitOfWork);
            this.clientDataAccess = new GenericDataAccess<Client>(this.unitOfWork);
            this.memberDataAccess = new GenericDataAccess<Member.Entities.Member>(this.unitOfWork);
            this.shoppingMallExchangeLogDataAccess = new GenericDataAccess<ShoppingMallExchangeLog>(this.unitOfWork);
            this.exchangeRecordDataAccess = new GenericDataAccess<ExchangeRecord>(this.unitOfWork);
        }

        public Optional<PrizeCreateResponse> Create(PrizeCreateRequest request, MallManager creator)
        {
            return logger.Transaction(() =>
            {
                PrizeCreateResponse response;
                MallPrize prize;

                prize = AutoMapperInstance.ConvertModel<PrizeCreateRequest, MallPrize>(request);
                if (prize.Price < 0)
                {
                    prize.Price = 0;
                }
                if (prize.ExtraFee < 0)
                {
                    prize.ExtraFee = 0;
                }
                if (prize.ShippingDepositFee < 0)
                {
                    prize.ShippingDepositFee = 0;
                }
                if (prize.CoinServiceCharge < 0)
                {
                    prize.CoinServiceCharge = 0;
                }
                if (prize.DepositServiceCharge < 0)
                {
                    prize.CoinServiceCharge = 0;
                }

                if (request.PhotoIds.Count > 0)
                {
                    prize.ThumbnailIndex = request.ThumbnailIndex >= 0 && request.ThumbnailIndex < request.PhotoIds.Count ?
                                           request.ThumbnailIndex :
                                           request.PhotoIds.Count > 0 ?
                                           0 : -1;
                }
                else
                {
                    prize.ThumbnailIndex = -1;
                }
                if (prize.ExpirationDays < 0)
                {
                    prize.ExpirationDays = 0;
                }
                if (prize.RestrictedReceivingWay == ReceivingWayEnum.None)
                    prize.RestrictedReceivingWay = ReceivingWayEnum.All;
                prize.CreateTime = DateTime.UtcNow;
                prize.Creator = creator;
                var create_result = this._Create(prize);
                if (!create_result)
                    throw new Exception(create_result.ErrorMessage);

                prize = create_result.Value;
                response = new PrizeCreateResponse();
                response.Prize = prize;
                if (!string.IsNullOrEmpty(request.CatalogId))
                {
                    using (PrizeCatalogRelationshipServant servant = new PrizeCatalogRelationshipServant(this.unitOfWork))
                    {
                        var relationship_result = servant.Create(request.CatalogId, prize);
                        if (!relationship_result)
                            throw new Exception(relationship_result.ErrorMessage);
                        response.Prize = relationship_result.Value.Prize;
                        response.Relationship = relationship_result.Value;
                    }
                }
                if (request.PhotoIds.Count > 0)
                {
                    prize.Photos = PhotoServant.ConnectPhotoWith(prize, request.PhotoIds);
                }

                return Optional<PrizeCreateResponse>.Ok(response);
            });
        }

        public Optional<MallPrize> Edit(PrizeEditRequest request, MallManager modifier)
        {
            return logger.Transaction(() =>
            {
                Optional<MallPrize> result;
                MallPrize prize;

                result = this.DetailBy(request.Id);
                if (!result || (prize = result.Value) == null)
                    return Optional<MallPrize>.Error("error");
                prize = AutoMapperInstance.ConvertModel<PrizeEditRequest, MallPrize>(request, prize);
                if (prize.Price < 0)
                {
                    prize.Price = 0;
                }
                if (prize.ExtraFee < 0)
                {
                    prize.ExtraFee = 0;
                }
                if (request.PhotoIds.Count > 0)
                {
                    prize.ThumbnailIndex = request.ThumbnailIndex >= 0 && request.ThumbnailIndex < request.PhotoIds.Count ?
                                           request.ThumbnailIndex :
                                           request.PhotoIds.Count > 0 ?
                                           0 : -1;
                }
                else
                {
                    prize.ThumbnailIndex = -1;
                }
                if (prize.ExpirationDays < 0)
                {
                    prize.ExpirationDays = 0;
                }
                if (prize.RestrictedReceivingWay == ReceivingWayEnum.None)
                    prize.RestrictedReceivingWay = ReceivingWayEnum.All;
                prize.ModifyTime = DateTime.UtcNow;
                prize.Modifier = modifier;
                if (request.PhotoIds.Count > 0)
                {
                    prize.Photos = PhotoServant.ConnectPhotoWith(prize, request.PhotoIds);
                }

                return this._Edit(prize);
            });
        }

        public Optional<string> EditSortWeight(PrizeSortWeightEditRequest request)
        {
            return logger.Transaction(() =>
            {
                Optional<MallPrize> result;
                MallPrize prize;

                result = this.DetailBy(request.Id);
                if (!result || (prize = result.Value) == null)
                    return Optional<string>.Error("error");

                Member.Entities.Prize prize_entity;
                prize_entity = this.prizeDataAccess.QueryByCondition(m => m.Id.ToString() == request.Id)
                                                    .FirstOrDefault();

                prize_entity.MallPrizeExtension.SortWeight = request.SortWeight;
                prizeDataAccess.Update(prize_entity);

                return Optional<string>.Ok("Success !!");

            });
        }

        public Optional<PrizeExchangeResponse> Exchange(PrizeExchangeRequest request, Models.Member creator)
        {
            return logger.Transaction(() =>
            {
                PrizeExchangeResponse response;
                bool is_valid;
                Optional<MallPrize> result;
                MallPrize prize;
                uint prize_cost;
                Optional<Models.Member> member_result;

                lock (key)
                {
                    if (request.ReceivingWay == ReceivingWayEnum.None)
                        return Optional<PrizeExchangeResponse>.Error("receiving way error");
                    is_valid = true;
                    result = this.DetailBy(request.PrizeId, is_valid);
                    if (!result)
                        return Optional<PrizeExchangeResponse>.Error(result.ErrorMessage);
                    prize = result.Value;

                    using (User.MemberServant member_servant = new User.MemberServant(this.unitOfWork))
                    using (User.MemberProfileServant profile_servant = new User.MemberProfileServant(this.unitOfWork))
                    using (PrizeExchangeServant prize_order_servant = new PrizeExchangeServant(this.unitOfWork))
                    {
                        if (creator == null)
                            return Optional<PrizeExchangeResponse>.Error("error");
                        member_result = member_servant.GetMemberWithProfile(creator.Id, (int)MemberProfileCategoryEnum.CurrencyPocket);
                        member_result.Value.Os = creator.Os;
                        if (!member_result)
                            return Optional<PrizeExchangeResponse>.Error("error");
                        creator = member_result.Value;

                        if (prize == null || !(prize.Inventory > 0))
                            return Optional<PrizeExchangeResponse>.Error("prize error");
                        prize_cost = 0;
                        prize_cost += (uint)(prize.Price > 0 ? prize.Price : 0);

                        if (request.ReceivingWay == ReceivingWayEnum.Shipping)
                            prize_cost += (uint)(prize.ExtraFee > 0 ? prize.ExtraFee : 0);

                        if (!(creator.Profile.CurrencyPocket.GetAmount(CurrencyType.CoinPoint) >= prize_cost))
                            return Optional<PrizeExchangeResponse>.Error("coin error");

                        prize.Inventory -= 1;
                        creator.Profile.CurrencyPocket.Consume(CurrencyType.CoinPoint, (int)prize_cost);
                        // update prize
                        if (!this._Edit(prize))
                            throw new Exception();
                        // update creator
                        if (!profile_servant.UpdatePocketWithoutValidation(creator))
                            throw new Exception();
                        // create record
                        var record_result = prize_order_servant.Create(request, prize, creator);
                        if (!record_result)
                            throw new Exception();
                        response = new PrizeExchangeResponse()
                        {
                            Prize = prize,
                            Member = creator,
                            Record = record_result.Value
                        };

                        return Optional<PrizeExchangeResponse>.Ok(response);
                    }
                }
            });
        }

        public Optional<string> Exchange(ViewModels.MallPrizeExchangeRequestViewModel request, string account)
        {
            return logger.Transaction(() =>
            {
                var member = memberDataAccess.QueryByCondition(x => x.Account == account).FirstOrDefault();
                if (member != null)
                {
                    var prize = prizeDataAccess.QueryByCondition(x => x.Id.ToString() == request.PrizeId).FirstOrDefault();
                    if (prize.PrizeRule.PrizeRuleType.TypeName == "晶幣商城")
                        if (prize != null && prize.MallPrizeExtension != null)
                        {
                            if (prize.Inventory > 0)
                            {
                                var prize_cost = new {
                                    price = prize.MallPrizeExtension.Price,
                                    shippingcoin = prize.MallPrizeExtension.ExtraFee,
                                    shippingdeposit = prize.MallPrizeExtension.ShippingDepositFee,
                                    coincharge = prize.MallPrizeExtension.CoinServiceCharge,
                                    depositcharge = prize.MallPrizeExtension.DepositServiceCharge
                                };

                                var coinpocket = member.MemberPocket.FirstOrDefault(x => x.CurrencyId == (int)CurrencyType.CoinPoint);
                                var depositpockets = member.MemberPocket.Where(x => x.CurrencyId != (int)CurrencyType.CoinPoint);

                                if((int)request.ShippingType == prize.ShippingType || prize.ShippingType == (int)ExchangeTypeName.Both)
                                {
                                    if (request.ShippingType == ExchangeTypeName.Delivery)
                                    {
                                        if (request.PayType == "coin")
                                        {
                                            if(prize_cost.shippingcoin > 0)
                                            {

                                            }
                                            else
                                            {
                                                return Optional<string>.Error("運費繳交錯誤!!");
                                            }
                                        }
                                        else if (request.PayType == "deposit")
                                        {
                                            if(prize_cost.shippingdeposit > 0)
                                            {

                                            }
                                            else
                                            {
                                                return Optional<string>.Error("運費繳交錯誤!!");
                                            }
                                        }
                                        else if (request.PayType == "free")
                                        {
                                            if(!(prize_cost.shippingcoin == 0 && prize_cost.shippingdeposit == 0))
                                                return Optional<string>.Error("運費繳交錯誤!!");
                                        }
                                        else
                                        {
                                            return Optional<string>.Error("運費繳交錯誤!!");
                                        }
                                    }
                                    else if (request.ShippingType == ExchangeTypeName.PickUpYouself)
                                    {

                                    }
                                    else
                                    {
                                        return Optional<string>.Error("選擇收取方式錯誤!!");
                                    }
                                }
                                else
                                {
                                    return Optional<string>.Error("選擇收取方式錯誤!!");
                                }
                                
                            }
                            return Optional<string>.Error("沒有庫存了!");
                        }
                    return Optional<string>.Error("無此商品!");
                }
                return Optional<string>.Error("查無此會員!");
            });
        }
        
        public Optional<PrizeAddCatalogResponse> AddCatalog(PrizeAddCatalogRequest request)
        {
            PrizeAddCatalogResponse response;
            Optional<Models.Mall.MallPrizeCatalogRelationship> relationship_result;

            return logger.Transaction(() =>
            {
                using (PrizeCatalogRelationshipServant relationship_servant = new PrizeCatalogRelationshipServant(this.unitOfWork))
                {
                    relationship_result = relationship_servant.Create(request.CatalogId, request.PrizeId);
                    if (!relationship_result)
                        return Optional<PrizeAddCatalogResponse>.Error("error");
                    response = new PrizeAddCatalogResponse()
                    {
                        Catalog = relationship_result.Value.Catalog,
                        Prize = relationship_result.Value.Prize,
                        Relationship = relationship_result.Value
                    };

                    return Optional<PrizeAddCatalogResponse>.Ok(response);
                }
            });
        }

        public Optional<Models.Mall.MallPrizeCatalogRelationship> RemoveCatalog(PrizeRemoveCatalogRequest request)
        {
            return logger.Transaction(() =>
            {
                using (PrizeCatalogRelationshipServant relationship_servant = new PrizeCatalogRelationshipServant(this.unitOfWork))
                {
                    return relationship_servant.Delete(request.CatalogId, request.PrizeId);
                }
            });
        }

        public Optional<bool> IsExisted(string id)
        {
            bool is_existed;

            is_existed = false;
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            is_existed = PrizeServant.Prizes.Any(m => m.Id == id);
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            is_existed = this.mallPrizeExtensionDataAccess.QueryByCondition(m => true)
                                                          .Any(m => m.Id.ToString() == id);
#endif

            return Optional<bool>.Ok(is_existed);
        }

        public Optional<MallPrize> GetBy(string id)
        {
            return this.DetailBy(id);
        }

        public Optional<MallPrize> DetailBy(string id)
        {
            bool is_valid;

            is_valid = false;

            return this.DetailBy(id, is_valid);
        }

        public Optional<MallPrize> DetailBy(string id, bool is_valid)
        {
            MallManager owner;

            owner = null;

            return this.DetailBy(id, is_valid, owner);
        }

        public Optional<MallPrize> DetailBy(string id, MallManager owner)
        {
            bool is_valid;

            is_valid = false;

            return this.DetailBy(id, is_valid, owner);
        }

        public Optional<MallPrize> DetailBy(string id, bool is_valid, MallManager owner)
        {
            return logger.TryCatch(() =>
            {
                MallPrize prize;

                if (string.IsNullOrEmpty(id))
                    return Optional<MallPrize>.Ok(null);

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
                var memory_query = PrizeServant.Prizes.AsQueryable();

                if (is_valid)
                    memory_query = memory_query.Where(m => m.IsPublic == true);

                if (owner != null)
                    memory_query = memory_query.Where(m => m.Creator.Id == owner.Id);

                prize = memory_query.Where(m => m.Id == id)
                                    .FirstOrDefault();
                if (prize != null)
                {
                    prize.Photos = PhotoServant.Photos.Where(m => m.PrizeId == prize.Id)
                                                      .ToList();
                }
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE

                var prize_query = this.prizeDataAccess.QueryByCondition(m => true)
                                                      .Join(this.mallPrizeExtensionDataAccess.QueryByCondition(m => true),
                                                            m => m.Id,
                                                            n => n.Id,
                                                            (m, n) => new { Prize = m, Extension = n })
                                                      .Join(this.clientDataAccess.QueryByCondition(c => true),
                                                            p => p.Prize.ClinetGUID,
                                                            c => c.ClientGUID,
                                                            (p, c) => new { Prize = p.Prize, Extension = p.Extension, Client = c });

                if (is_valid)
                {
                    prize_query = prize_query.Where(m => m.Prize.Publish == true);
                }

                //if (owner != null)
                //{
                //    prize_query = prize_query.Where(m => m.);
                //}

                if (prize_query.Any(m => m.Prize.Id.ToString() == id))
                {
                    var prize_entity = prize_query.First(m => m.Prize.Id.ToString() == id);
                    prize = AutoMapperInstance.ConvertModel<Member.Entities.Prize, MallPrize>(prize_entity.Prize);
                    prize = AutoMapperInstance.ConvertModel<MallPrizeExtension, MallPrize>(prize_entity.Extension, prize);
                    prize.ClientName = prize_entity.Client.Name;
                }
                else
                {
                    prize = null;
                }
                if (prize != null)
                {
                    prize.Photos = PhotoServant.ListBy(prize.Id, false)
                                               .ToList();
                }
#endif

                return Optional<MallPrize>.Ok(prize);
            });
        }

        public Optional<List<SelectListItem>> ClientList()
        {
            return logger.TryCatch(() =>
            {
                var list = clientDataAccess.QueryByCondition(x => x.ClientType == ClientTypeCode.SpecialStore).OrderBy(x => x.ClientId)
                .Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.ClientGUID.ToString()
                }).ToList();
                return Optional<List<SelectListItem>>.Ok(list);
            });
        }

        public Optional<List<MallPrize>> List()
        {
            MallManager owner;

            owner = null;

            return this.ListBy(owner);
        }

        public Optional<List<MallPrize>> ListBy(bool is_valid)
        {
            return this.ListBy(is_valid, string.Empty);
        }

        public Optional<List<MallPrize>> ListBy(bool is_valid, string catalog_id)
        {
            MallManager owner;

            owner = null;

            return this.ListBy(is_valid, catalog_id, owner);
        }

        public Optional<List<MallPrize>> ListBy(MallManager owner)
        {
            bool is_valid;
            string catalog_id;

            is_valid = false;
            catalog_id = string.Empty;

            return this.ListBy(is_valid, catalog_id, owner);
        }

        public Optional<List<MallPrize>> ListBy(bool is_valid, string catalog_id, MallManager owner)
        {
            return logger.TryCatch(() =>
            {
                List<MallPrize> prizes;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
                var memory_query = PrizeServant.Prizes.AsQueryable();

                if (is_valid)
                    memory_query = memory_query.Where(m => m.IsPublic == true);

                if (!string.IsNullOrEmpty(catalog_id))
                {
                    memory_query = memory_query.Join(PrizeCatalogRelationshipServant.Relationships.Where(m => m.CatalogId == catalog_id),
                                                     m => m.Id,
                                                     n => n.PrizeId,
                                                     (m, n) => m);
                }

                prizes = memory_query.ToList();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
                var prize_query = this.prizeDataAccess.QueryByCondition(m => true)
                                                      .Join(this.mallPrizeExtensionDataAccess.QueryByCondition(m => true),
                                                            m => m.Id,
                                                            n => n.Id,
                                                            (m, n) => new { Prize = m, Extension = n });

                if (is_valid)
                {
                    prize_query = prize_query.Where(m => m.Prize.Publish == true);
                }

                if (!string.IsNullOrEmpty(catalog_id))
                {
                    prize_query = prize_query.Where(m => m.Extension.MallCatalog.Any(n => n.Id == catalog_id));
                }

                //if (owner != null)
                //{
                //    prize_query = prize_query.Where(m => m.);
                //}

                var prizes_entity = prize_query.ToList();
                prizes = new List<MallPrize>();
                foreach (var prize_entity in prizes_entity)
                {
                    var prize = AutoMapperInstance.ConvertModel<Member.Entities.Prize, MallPrize>(prize_entity.Prize);
                    prize = AutoMapperInstance.ConvertModel<MallPrizeExtension, MallPrize>(prize_entity.Extension, prize);

                    prizes.Add(prize);
                }
#endif

                return Optional<List<MallPrize>>.Ok(prizes);
            });
        }

        public Optional<List<MallPrize>> ListByNoCatalog(bool is_valid)
        {
            return logger.TryCatch(() =>
            {
                List<MallPrize> prizes;
                var prize_query = this.prizeDataAccess.QueryByCondition(m => true)
                                                     .Join(this.mallPrizeExtensionDataAccess.QueryByCondition(m => true),
                                                           m => m.Id,
                                                           n => n.Id,
                                                           (m, n) => new { Prize = m, Extension = n });
                if (is_valid)
                {
                    prize_query = prize_query.Where(m => m.Prize.Publish == true);
                }

                prize_query = prize_query.Where(m => !m.Extension.MallCatalog.Any());

                var prizes_entity = prize_query.ToList();
                prizes = new List<MallPrize>();

                foreach (var prize_entity in prizes_entity)
                {
                    var prize = AutoMapperInstance.ConvertModel<Member.Entities.Prize, MallPrize>(prize_entity.Prize);
                    prize = AutoMapperInstance.ConvertModel<MallPrizeExtension, MallPrize>(prize_entity.Extension, prize);

                    prizes.Add(prize);

                }

                return Optional<List<MallPrize>>.Ok(prizes.OrderBy(x => x.SortWeight).ToList());
            });
        }

        public Optional<List<MallPrize>> ListBySearch(bool is_valid, string search_sign)
        {
            return logger.TryCatch(() =>
            {
                List<MallPrize> prizes;
                var prize_query = this.prizeDataAccess.QueryByCondition(m => (m.Name.IndexOf(search_sign) > -1) || (search_sign.IndexOf(m.Name) > -1) || (m.Description.IndexOf(search_sign) > -1))
                                                     .Join(this.mallPrizeExtensionDataAccess.QueryByCondition(m => true),
                                                           m => m.Id,
                                                           n => n.Id,
                                                           (m, n) => new { Prize = m, Extension = n });
                if (is_valid)
                {
                    prize_query = prize_query.Where(m => m.Prize.Publish == true);
                }

                var prizes_entity = prize_query.ToList();
                prizes = new List<MallPrize>();

                foreach (var prize_entity in prizes_entity)
                {
                    var prize = AutoMapperInstance.ConvertModel<Member.Entities.Prize, MallPrize>(prize_entity.Prize);
                    prize = AutoMapperInstance.ConvertModel<MallPrizeExtension, MallPrize>(prize_entity.Extension, prize);

                    prizes.Add(prize);

                }

                return Optional<List<MallPrize>>.Ok(prizes.OrderBy(x => x.SortWeight).ToList());
            });
        }

        public Optional<List<MallPrize>> ListByAllCatalog(bool is_valid)
        {
            return logger.TryCatch(() =>
            {
                List<MallPrize> prizes;
                var prize_query = this.prizeDataAccess.QueryByCondition(m => true)
                                                     .Join(this.mallPrizeExtensionDataAccess.QueryByCondition(m => true),
                                                           m => m.Id,
                                                           n => n.Id,
                                                           (m, n) => new { Prize = m, Extension = n });
                if (is_valid)
                {
                    prize_query = prize_query.Where(m => m.Prize.Publish == true);
                }

                var prizes_entity = prize_query.ToList();
                prizes = new List<MallPrize>();

                foreach (var prize_entity in prizes_entity)
                {
                    var prize = AutoMapperInstance.ConvertModel<Member.Entities.Prize, MallPrize>(prize_entity.Prize);
                    prize = AutoMapperInstance.ConvertModel<MallPrizeExtension, MallPrize>(prize_entity.Extension, prize);

                    prizes.Add(prize);

                }

                return Optional<List<MallPrize>>.Ok(prizes.OrderBy(x => x.SortWeight).ToList());
            });
        }

        public ViewModels.MallPrizeListViewModel ListPrizeSetPage(ViewModels.MallPrizeListViewModel vm, int pagesize, int currentpage)
        {
            ViewModels.MallPrizeListViewModel result = vm;
            int _totalnumber = vm.PrizeList.Count();
            int _totalpage = _totalnumber % pagesize == 0 ? _totalnumber / pagesize : _totalnumber / pagesize + 1;
            int _currentpage = currentpage < 1 ? 1 : currentpage > _totalpage ? _totalpage : currentpage;

            result.TotalNumber = _totalnumber;
            result.TotalPage = _totalpage;
            result.PrizeList = vm.PrizeList.Skip((_currentpage - 1) * pagesize).Take(pagesize).ToList();

            return result;

        }

        internal Optional<MallPrize> _Create(MallPrize prize)
        {
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            MallPrizeExtension prize_extension_entity;
            var name = "珂珂瑪物聯網";
            if (prize.ClientId == null)
                prize.ClientId = ClientRecord.First(m => m.Name == name).ClientGUID.ToString();

            Member.Entities.Prize prize_entity;
            prize_entity = AutoMapperInstance.ConvertModel<MallPrize, Member.Entities.Prize>(prize);
            prize_entity.GUID = Guid.NewGuid();
            prize_entity.Title = VirtualExchangeRecordTypeCode.Mall.ToDescription();
            prize_entity.PrizeRuleId = DefaultPrizeRuleId;
            prize_entity.AttributeId = !prize.IsVoucher ? (int)PrizeAttributeName.Entity : (int)PrizeAttributeName.Virtual;
            prize_entity.UpdateDateTime = prize_entity.CreateDateTime;
            prize_extension_entity = AutoMapperInstance.ConvertModel<MallPrize, MallPrizeExtension>(prize);
            prize_entity.MallPrizeExtension = prize_extension_entity;

            this.prizeDataAccess.Add(prize_entity);

            prize.Id = prize_entity.Id.ToString();
#endif
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            if (!PrizeServant.Prizes.Any(m => m.Id == prize.Id))
                PrizeServant.Prizes.Add(prize);
#endif

            return Optional<MallPrize>.Ok(prize);
        }

        internal Optional<MallPrize> _Edit(MallPrize prize)
        {
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE

            Member.Entities.Prize prize_entity;
            prize_entity = this.prizeDataAccess.QueryByCondition(m => m.Id.ToString() == prize.Id)
                                                .FirstOrDefault();
            if (prize_entity == null)
                throw new Exception(string.Format("prize entity (id = {0}) does not exist", prize.Id));
            prize_entity = AutoMapperInstance.ConvertModel<MallPrize, Member.Entities.Prize>(prize, prize_entity);
            prize_entity.AttributeId = !prize.IsVoucher ? (int)PrizeAttributeName.Entity : (int)PrizeAttributeName.Virtual;
            prize_entity.MallPrizeExtension = AutoMapperInstance.ConvertModel<MallPrize, MallPrizeExtension>(prize, prize_entity.MallPrizeExtension);
            this.prizeDataAccess.Update(prize_entity);
#endif

            return Optional<MallPrize>.Ok(prize);
        }

        public void Dispose()
        {
            this.prizeDataAccess.Dispose();
        }
    }
}
