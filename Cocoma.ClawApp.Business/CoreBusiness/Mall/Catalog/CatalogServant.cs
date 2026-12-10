using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.Models.Error;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Catalog;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.Catalog
{
    public class CatalogServant : ServantBase<Member.Entities.MallCatalog>, IDisposable
    {
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
        internal static List<MallCatalog> Catalogs = new List<MallCatalog>();
        static CatalogServant()
        {
            List<Tuple<string, string, string>> list = new List<Tuple<string, string, string>>()
            {
                new Tuple<string, string, string>("時尚精品", "時尚配件", "AAA"),
                new Tuple<string, string, string>("節能家電", "廚房家電", "BBB"),
                new Tuple<string, string, string>("DDD", "EEE", "FFF"),
                new Tuple<string, string, string>("GGG", "HHH", "III"),
            };
            using (CatalogServant servant = new CatalogServant())
            {
                foreach (var item in list)
                {
                    Optional<MallCatalog> result;
                    var exist_result = servant.IsExisted(item.Item1, null);
                    if (exist_result && !exist_result.Value)
                    {
                        result = servant.Create(new MallCatalogCreateRequest() { Name = item.Item1 });
                        exist_result = servant.IsExisted(item.Item2, item.Item1);
                        if (exist_result && !exist_result.Value)
                        {
                            result = servant.Create(new MallCatalogCreateRequest() { Name = item.Item2, ParentId = result.Value.Id });
                            exist_result = servant.IsExisted(item.Item3, item.Item2);
                            if (exist_result && !exist_result.Value)
                                result = servant.Create(new MallCatalogCreateRequest() { Name = item.Item3, ParentId = result.Value.Id });
                        }
                    }
                }
            }
        }
#endif

        public CatalogServant() : this(null)
        { }
        public CatalogServant(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.dataAccess = new GenericDataAccess<Member.Entities.MallCatalog>(this.unitOfWork);
        }

        public Optional<MallCatalog> Create(MallCatalogCreateRequest request)
        {
            MallCatalog parent;
            MallCatalog catalog;

            return logger.Transaction(() =>
            {
                var duplicate_result = this.IsExisted(request.Name, request.ParentId);
                if (duplicate_result && duplicate_result.Value)
                    return Optional<MallCatalog>.Error("error");
                parent = null;
                if (!string.IsNullOrEmpty(request.ParentId))
                {
                    var result = this.GetBy(request.ParentId);
                    if (result)
                        parent = result.Value;
                    else
                        return Optional<MallCatalog>.Error("error");
                }
                catalog = AutoMapperInstance.ConvertModel<MallCatalogCreateRequest, MallCatalog>(request);
                catalog.Parent = parent;
                catalog.IsLast = true;
                if (parent != null)
                    parent.IsLast = false;
                if (string.IsNullOrEmpty(catalog.Name))
                    return Optional<MallCatalog>.Error("error");

                return this._Create(catalog);
            });
        }

        public Optional<MallCatalog> Edit(MallCatalogEditRequest request)
        {
            MallCatalog parent;
            MallCatalog catalog;

            return logger.Transaction(() =>
            {
                var duplicate_result = this.IsExisted(request.Name, request.ParentId);
                if (duplicate_result && duplicate_result.Value)
                    return Optional<MallCatalog>.Error(ErrorCode.DataDuplicate.ToString(), (int)ErrorCode.DataDuplicate);
                var result = this.GetBy(request.Id);
                if (!result || result.Value == null)
                    return Optional<MallCatalog>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);
                catalog = result.Value;
                if (!string.IsNullOrEmpty(request.ParentId))
                {
                    result = this.GetBy(request.ParentId);
                    if (!result || result.Value == null)
                        return Optional<MallCatalog>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);
                    parent = result.Value;
                }
                else
                {
                    parent = null;
                }
                catalog.Parent = parent;
                catalog = AutoMapperInstance.ConvertModel<MallCatalogEditRequest, MallCatalog>(request, catalog);

                return this._Edit(catalog);
            });
        }

        public Optional<MallCatalog> Delete(MallCatalogDeleteRequest request)
        {
            MallCatalog catalog;

            var catalog_result = this.GetBy(request.Id);
            if (!catalog_result && catalog_result.Value == null)
                return Optional<MallCatalog>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);

            catalog = catalog_result.Value;

            return this.Delete(catalog);
        }

        public Optional<MallCatalog> Delete(MallCatalog catalog)
        {
            List<MallCatalog> children;

            return logger.Transaction(() =>
            {
                if (catalog == null)
                    return Optional<MallCatalog>.Error(ErrorCode.NullParameter.ToString(), (int)ErrorCode.NullParameter);
                var list_result = this.ListBy(catalog.Id);
                if (!list_result)
                    return Optional<MallCatalog>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);

                children = list_result.Value;
                foreach (var child in children)
                {
                    var delete_result = this.Delete(child);
                    if (!delete_result)
                        throw new Exception();
                }
                catalog.Children = children.Cast<Models.Catalog>()
                                           .ToList();

                // remove relationship
                using(PrizeCatalogRelationshipServant servant = new PrizeCatalogRelationshipServant())
                {
                    var relationship_result = servant.Delete(new PrizeCatalogRelationshipDeleteCatalogRequest() { CatalogId = catalog.Id });
                    if (!relationship_result)
                        throw new Exception();
                }

                return this._Delete(catalog);
            });
        }

        public Optional<bool> IsExisted(string name, string parent_id)
        {
            bool existed;

            existed = false;
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            existed = CatalogServant.Catalogs.Any(m => m.Name == name && ((m.Parent == null && string.IsNullOrEmpty(parent_id)) || (m.Parent != null && m.Parent.Id == parent_id)));
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            existed = this.dataAccess.QueryByCondition(m => true)
                                     .Any(m => m.Name == name && ((m.ParentId == null && string.IsNullOrEmpty(parent_id)) || (m.ParentId != null && m.ParentId == parent_id)));
#endif

            return Optional<bool>.Ok(existed);
        }

        public Optional<MallCatalog> GetBy(string id)
        {
            MallCatalog catalog;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            var memory_query = CatalogServant.Catalogs.AsQueryable();

            catalog = memory_query.Where(m => m.Id == id)
                                  .FirstOrDefault();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var query = this.dataAccess.QueryByCondition(m => true);

            var catalog_entity = query.Where(m => m.Id == id)
                                      .FirstOrDefault();
            catalog = AutoMapperInstance.ConvertModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalog_entity);
#endif
            return Optional<MallCatalog>.Ok(catalog);
        }

        public Optional<List<MallCatalog>> List()
        {
            List<MallCatalog> catalogs;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            var memory_query = CatalogServant.Catalogs.AsQueryable();

            catalogs = memory_query.OrderBy(m => m.Name)
                                   .ToList();
#endif

#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var query = this.dataAccess.QueryByCondition(m => true);

            var catalogs_entity = query.OrderBy(m => m.Name)
                                       .ToList();
            catalogs = AutoMapperInstance.ConvertListModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalogs_entity);
#endif

            return Optional<List<MallCatalog>>.Ok(catalogs);
        }

        public Optional<List<MallCatalog>> ListTopLayer()
        {
            List<MallCatalog> catalogs;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            var memory_query = CatalogServant.Catalogs.AsQueryable();

            catalogs = memory_query.Where(m => m.Parent == null)
                                   .OrderBy(m => m.Name)
                                   .ToList();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var query = this.dataAccess.QueryByCondition(m => true);

            var catalogs_entity = query.Where(m => m.ParentId == null)
                                       .OrderBy(m => m.Name)
                                       .ToList();
            catalogs = AutoMapperInstance.ConvertListModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalogs_entity);
#endif

            return Optional<List<MallCatalog>>.Ok(catalogs);
        }

        public Optional<List<MallCatalog>> ListBy(string parent_id)
        {
            List<MallCatalog> catalogs;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            var memory_query = CatalogServant.Catalogs.AsQueryable();

            catalogs = memory_query.Where(m =>
                                                m.Parent != null ?
                                                m.Parent.Id == parent_id :
                                                false
                                         )
                                   .OrderBy(m => m.Name)
                                   .ToList();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var query = this.dataAccess.QueryByCondition(m => true);

            var catalogs_entity = query.Where(m => m.ParentId != null ? m.ParentId == parent_id : false)
                                       .OrderBy(m => m.Name)
                                       .ToList();
            catalogs = AutoMapperInstance.ConvertListModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalogs_entity);
#endif

            return Optional<List<MallCatalog>>.Ok(catalogs);
        }

        public Optional<List<MallCatalog>> ListDetail()
        {
            List<MallCatalog> catalogs;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            var memory_query = CatalogServant.Catalogs.AsQueryable();

            catalogs = memory_query.OrderBy(m => m.Name)
                                   .ToList();
#endif

#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var query = this.dataAccess.QueryByCondition(m => true);

            var catalogs_entity = query.GroupJoin(this.dataAccess.QueryByCondition(m => true),
                                                  m => m.ParentId,
                                                  n => n.Id,
                                                  (m, g) => new { Catalog = m, g })
                                       .SelectMany(m => m.g.DefaultIfEmpty(),
                                                   (m, n) => new { Catalog = m.Catalog, Parent = n })
                                       .OrderBy(m => m.Catalog.Name)
                                       .ToList();
            catalogs = new List<MallCatalog>();
            foreach (var catalog_entity in catalogs_entity)
            {
                var catalog = AutoMapperInstance.ConvertModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalog_entity.Catalog);
                catalog.Parent = AutoMapperInstance.ConvertModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalog_entity.Parent);

                catalogs.Add(catalog);
            }
#endif

            return Optional<List<MallCatalog>>.Ok(catalogs);
        }

        public Optional<List<MallCatalog>> ListDetailBy(string parent_id)
        {
            List<MallCatalog> catalogs;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            var memory_query = CatalogServant.Catalogs.AsQueryable();

            catalogs = memory_query.Where(m =>
                                                m.Parent != null ?
                                                m.Parent.Id == parent_id :
                                                false
                                         )
                                   .OrderBy(m => m.Name)
                                   .ToList();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var query = this.dataAccess.QueryByCondition(m => true);

            query = query.Where(m => m.ParentId != null ? m.ParentId == parent_id : false);
            var catalogs_entity = query.GroupJoin(this.dataAccess.QueryByCondition(m => true),
                                                  m => m.ParentId,
                                                  n => n.Id,
                                                  (m, g) => new { Catalog = m, g })
                                       .SelectMany(m => m.g.DefaultIfEmpty(),
                                                   (m, n) => new { m.Catalog, Parent = n })
                                       .OrderBy(m => m.Catalog.Name)
                                       .ToList();
            catalogs = new List<MallCatalog>();
            foreach (var catalog_entity in catalogs_entity)
            {
                var catalog = AutoMapperInstance.ConvertModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalog_entity.Catalog);
                catalog.Parent = AutoMapperInstance.ConvertModel<Member.Entities.MallCatalog, Models.Mall.MallCatalog>(catalog_entity.Parent);

                catalogs.Add(catalog);
            }
#endif

            return Optional<List<MallCatalog>>.Ok(catalogs);
        }

        internal Optional<MallCatalog> _Create(MallCatalog catalog)
        {
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            CatalogServant.Catalogs.Add(catalog);
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var catalog_entity = AutoMapperInstance.ConvertModel<MallCatalog, Member.Entities.MallCatalog>(catalog);

            this.dataAccess.Add(catalog_entity);
#endif

            return Optional<MallCatalog>.Ok(catalog);
        }

        internal Optional<MallCatalog> _Edit(MallCatalog catalog)
        {
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var catalog_entity = this.dataAccess.QueryByCondition(m => m.Id == catalog.Id)
                                                .FirstOrDefault();
            if (catalog_entity == null)
                return Optional<MallCatalog>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);

            catalog_entity = AutoMapperInstance.ConvertModel<MallCatalog, Member.Entities.MallCatalog>(catalog, catalog_entity);
            this.dataAccess.Update(catalog_entity);
#endif

            return Optional<MallCatalog>.Ok(catalog);
        }

        internal Optional<MallCatalog> _Delete(MallCatalog catalog)
        {
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            CatalogServant.Catalogs.Remove(catalog);
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            var catalog_entity = this.dataAccess.QueryByCondition(m => m.Id == catalog.Id)
                                                .FirstOrDefault();
            if (catalog_entity == null)
                return Optional<MallCatalog>.Error(ErrorCode.DataNotFound.ToString(), (int)ErrorCode.DataNotFound);

            this.dataAccess.Delete(catalog_entity);
#endif

            return Optional<MallCatalog>.Ok(catalog);
        }

        public override void Dispose()
        {
            this.dataAccess.Dispose();
        }
    }
}
