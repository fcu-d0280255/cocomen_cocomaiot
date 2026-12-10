using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Catalog;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.Models.Error;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Catalog;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize
{
    public class PrizeCatalogRelationshipServant : ServantBase, IDisposable
    {
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
        internal static List<MallPrizeCatalogRelationship> Relationships = new List<MallPrizeCatalogRelationship>();
#endif

        private GenericDataAccess<Member.Entities.MallCatalog> mallCatalogDataAccess = null;
        private GenericDataAccess<MallPrizeExtension> mallPrizeExtensionDataAccess = null;

        public PrizeCatalogRelationshipServant() : this(null)
        { }
        public PrizeCatalogRelationshipServant(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.mallCatalogDataAccess = new GenericDataAccess<Member.Entities.MallCatalog>(this.unitOfWork);
            this.mallPrizeExtensionDataAccess = new GenericDataAccess<MallPrizeExtension>(this.unitOfWork);
        }

        public Optional<MallPrizeCatalogRelationship> Create(string catalog_id, string prize_id)
        {
            MallPrizeCatalogRelationship relationship;
            MallPrize prize;
            Models.Mall.MallCatalog catalog;
            Optional<MallPrize> prize_result;
            Optional<Models.Mall.MallCatalog> catalog_result;

            return logger.Transaction(() =>
            {
                using (CatalogServant catalog_servant = new CatalogServant(this.unitOfWork))
                using (PrizeServant prize_servant = new PrizeServant(this.unitOfWork))
                {
                    var duplicate_result = this.IsExisted(catalog_id, prize_id);
                    if (!duplicate_result || duplicate_result.Value)
                        return Optional<MallPrizeCatalogRelationship>.Error(ErrorCode.DataDuplicate.ToString(), (int)ErrorCode.DataDuplicate);
                    catalog_result = catalog_servant.GetBy(catalog_id);
                    if (!catalog_result || catalog_result.Value == null)
                        return Optional<MallPrizeCatalogRelationship>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);
                    catalog = catalog_result.Value;
                    prize_result = prize_servant.GetBy(prize_id);
                    if (!prize_result || prize_result.Value == null)
                        return Optional<MallPrizeCatalogRelationship>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);
                    prize = prize_result.Value;
                    relationship = new MallPrizeCatalogRelationship()
                    {
                        CatalogId = catalog.Id,
                        PrizeId = prize.Id,
                        Catalog = catalog,
                        Prize = prize
                    };

                    return this._Create(relationship);
                }
            });
        }

        public Optional<MallPrizeCatalogRelationship> Create(string catalog_id, MallPrize prize)
        {
            if (prize == null)
                return Optional<MallPrizeCatalogRelationship>.Error(ErrorCode.NullParameter.ToString(), (int)ErrorCode.NullParameter);

            return this.Create(catalog_id, prize.Id);
        }

        public Optional<MallPrizeCatalogRelationship> Delete(string catalog_id, string prize_id)
        {
            Optional<MallPrizeCatalogRelationship> relationship_result;
            MallPrizeCatalogRelationship relationship;

            return logger.Transaction(() =>
            {
                relationship_result = this.GetBy(catalog_id, prize_id);
                if (!relationship_result || relationship_result.Value == null)
                    return Optional<MallPrizeCatalogRelationship>.Error("error");
                relationship = relationship_result.Value;

                return this._Delete(relationship);
            });
        }

        public Optional<List<MallPrizeCatalogRelationship>> Delete(PrizeCatalogRelationshipDeleteCatalogRequest request)
        {
            List<MallPrizeCatalogRelationship> relations;

            return logger.Transaction(() =>
            {
                /*if (!string.IsNullOrEmpty(request.CatalogId) && !string.IsNullOrEmpty(request.PrizeId))
                {
                    throw new NotImplementedException();
                }
                else*/ if (!string.IsNullOrEmpty(request.CatalogId))
                {
                    var list_result = this.ListBy(request.CatalogId);
                    if (!list_result)
                        return Optional<List<MallPrizeCatalogRelationship>>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);

                    relations = list_result.Value;
                    if (relations.Count == 0)
                        return Optional<List<MallPrizeCatalogRelationship>>.Ok(relations);

                    return this._Delete(relations);
                }
                //else if (!string.IsNullOrEmpty(request.PrizeId))
                //{
                //    throw new NotImplementedException();
                //}
                else
                {
                    return Optional<List<MallPrizeCatalogRelationship>>.Error(ErrorCode.ValidationFail.ToString(), (int)ErrorCode.ValidationFail);
                }
            });
        }

        public Optional<bool> IsExisted(string catalog_id, string prize_id)
        {
            bool is_existed;

            is_existed = false;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            is_existed = PrizeCatalogRelationshipServant.Relationships.Any(m => m.CatalogId == catalog_id && m.PrizeId == prize_id);
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            is_existed = this.mallCatalogDataAccess.QueryByCondition(m => true)
                                                   .Any(m => m.Id == catalog_id && m.MallPrizeExtension.Any(n => n.Id.ToString() == prize_id));
#endif

            return Optional<bool>.Ok(is_existed);
        }

        public Optional<MallPrizeCatalogRelationship> GetBy(string catalog_id, string prize_id)
        {
            MallPrizeCatalogRelationship relationship;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            relationship = PrizeCatalogRelationshipServant.Relationships.Where(m => m.CatalogId == catalog_id && m.PrizeId == prize_id)
                                                                        .FirstOrDefault();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var catalog_entity = this.mallCatalogDataAccess.QueryByCondition(m => true)
                                                         .Where(m => m.Id == catalog_id && m.MallPrizeExtension.Any(n => n.Id.ToString() == prize_id))
                                                         .FirstOrDefault();
            relationship = catalog_entity != null ? new MallPrizeCatalogRelationship()
                                                    {
                                                        CatalogId = catalog_entity.Id,
                                                        PrizeId = prize_id
                                                    } : null;
#endif
            return Optional<MallPrizeCatalogRelationship>.Ok(relationship);
        }

        public Optional<List<Models.Mall.MallCatalog>> ListCatalogsBy(string prize_id)
        {
            List<Models.Mall.MallCatalog> catalogs;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            catalogs = PrizeCatalogRelationshipServant.Relationships.Where(m => m.PrizeId == prize_id)
                                                                    .Join(CatalogServant.Catalogs, m => m.CatalogId, n => n.Id, (m, n) => n)
                                                                    .ToList();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var prize_entity = this.mallPrizeExtensionDataAccess.QueryByCondition(m => m.Id.ToString() == prize_id)
                                                                .FirstOrDefault();
            var catalogs_entity = prize_entity != null ? prize_entity.MallCatalog.ToList() : new List<Member.Entities.MallCatalog>();
            catalogs = AutoMapperInstance.ConvertListModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalogs_entity);
#endif
            return Optional<List<Models.Mall.MallCatalog>>.Ok(catalogs);
        }

        public Optional<List<MallPrizeCatalogRelationship>> ListBy(string catalog_id)
        {
            List<MallPrizeCatalogRelationship> relations;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            relations = Relationships.Where(m => m.CatalogId == catalog_id)
                                     .ToList();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var catalog_entity = this.mallCatalogDataAccess.QueryByCondition(m => m.Id == catalog_id)
                                                           .FirstOrDefault();
            relations = catalog_entity != null ?
                        catalog_entity.MallPrizeExtension.Select(m => new MallPrizeCatalogRelationship()
                                                         {
                                                             CatalogId = catalog_id,
                                                             PrizeId = m.Id.ToString()
                                                         })
                                                         .ToList() :
                        new List<MallPrizeCatalogRelationship>();
#endif

            return Optional<List<MallPrizeCatalogRelationship>>.Ok(relations);
        }

        internal Optional<MallPrizeCatalogRelationship> _Create(MallPrizeCatalogRelationship relationship)
        {

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            PrizeCatalogRelationshipServant.Relationships.Add(relationship);
#endif

#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var catalog = this.mallCatalogDataAccess.QueryByCondition(m => m.Id == relationship.CatalogId)
                                                    .FirstOrDefault();
            var mall_prize = this.mallPrizeExtensionDataAccess.QueryByCondition(m => m.Id.ToString() == relationship.PrizeId)
                                                              .FirstOrDefault();
            catalog.MallPrizeExtension.Add(mall_prize);
            this.mallCatalogDataAccess.Update(catalog);
#endif

            return Optional<MallPrizeCatalogRelationship>.Ok(relationship);
        }

        internal Optional<MallPrizeCatalogRelationship> _Delete(MallPrizeCatalogRelationship relationship)
        {

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            PrizeCatalogRelationshipServant.Relationships.Remove(relationship);
#endif

#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var catalog = this.mallCatalogDataAccess.QueryByCondition(m => m.Id == relationship.CatalogId)
                                                    .FirstOrDefault();
            var mall_prize = this.mallPrizeExtensionDataAccess.QueryByCondition(m => m.Id.ToString() == relationship.PrizeId)
                                                              .FirstOrDefault();
            catalog.MallPrizeExtension.Remove(mall_prize);
            this.mallCatalogDataAccess.Update(catalog);
#endif

            return Optional<MallPrizeCatalogRelationship>.Ok(relationship);
        }

        internal Optional<List<MallPrizeCatalogRelationship>> _Delete(List<MallPrizeCatalogRelationship> relationships)
        {

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            PrizeCatalogRelationshipServant.Relationships.RemoveAll(m => relationships.Contains(m));
#endif

#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            foreach (var relationship in relationships)
            {
                var catalog = this.mallCatalogDataAccess.QueryByCondition(m => m.Id == relationship.CatalogId)
                                                    .FirstOrDefault();
                var mall_prize = this.mallPrizeExtensionDataAccess.QueryByCondition(m => m.Id.ToString() == relationship.PrizeId)
                                                                  .FirstOrDefault();
                catalog.MallPrizeExtension.Remove(mall_prize);
                this.mallCatalogDataAccess.Update(catalog);
            }
#endif

            return Optional<List<MallPrizeCatalogRelationship>>.Ok(relationships);
        }

        public void Dispose()
        {
            this.mallCatalogDataAccess.Dispose();
            this.mallPrizeExtensionDataAccess.Dispose();
        }
    }
}
