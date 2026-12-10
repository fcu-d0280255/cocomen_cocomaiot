using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.Libary.Utility;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace Binodata.ClawDevice.Management.Business.DBBusiness
{
    public class EntityAccess<DbContextSubType, Entity>
                where DbContextSubType : DbContext, new()
                where Entity : class, new()
    {
        public static List<T> Find<T>(Expression<Func<Entity, bool>> predicate, Expression<Func<Entity, T>> selector)
        {
            return QueryContext(repo =>
            {
                return repo.FindBy(predicate).Select(selector).ToList();
            });
        }
        
        public static List<T> Find<T>(Expression<Func<Entity, bool>> predicate)
         where T : new()
        {
            return QueryContext(repo =>
            {
                return MapProperty.MapAll<T, Entity>(repo.FindBy(predicate).ToList()).ToList();
            });
        }
        
        public static List<T> FindAll<T>()
            where T : new()
        {
            return Find<T>( m => true );
        }
        
        public static T First<T>(Expression<Func<Entity, bool>> predicate)
            where T : new()
        {
            return QueryContext( repo =>
            {
                var query = repo.FindBy(predicate);
                if (query.Any())
                    return MapProperty.Mapping<T, Entity>(query.First());
                else
                    throw new Exception("Single<T>: Can not Find Any Entity");
            });
        }

        public static Entity Create<T>(T vo, Action<Entity> select = null)
        {
            return ModifyContext(repo =>
            {
                var result = AutoMapperInstance.ConvertModel<T, Entity>(vo);
                if (select != null)
                    select(result);

                repo.Add(result);
                return result;
            });
        }


        public static T CreateBy<T,OtherEntity>( T vo, Expression<Func<OtherEntity, bool>> predicate, Action<Entity, IQueryable<OtherEntity>> modify)
            where OtherEntity : class, new()
        {
            return ModifyContext<T,OtherEntity>( ( repo, otherRepo ) =>
            {
                var result = MapProperty.Mapping<Entity,T>(vo);
                modify ( result, otherRepo.FindBy(predicate)  );
                repo.Add(result);
                return vo;
            });
        }

        public static T UpdateFirst<T>(Expression<Func<Entity, bool>> predicate, T vo)
        {
            return ModifyContext( repo =>
            {
                var query = repo.FindBy(predicate);
                if (query.Any())
                {
                    query.First().OverrideBy(vo);
                    return vo;
                }

               throw new Exception("UpdateFirst<T,ValuleModel>: Can not Find Any Entity");
            });
        }

        public static T UpdateFirstBy<T, OtherEntity>(Expression<Func<Entity, bool>> predicate, Expression<Func<OtherEntity, bool>> predicate2, T vo, Action<Entity, IQueryable<OtherEntity>> modify)
            where OtherEntity : class, new()
        {
            return ModifyContext<T,OtherEntity>( (repo, otherRepo) =>
            {
                var query = repo.FindBy(predicate);
                if (query.Any())
                {
                    var entity = query.First();
                    entity.OverrideBy(vo);
                    modify( entity, otherRepo.FindBy(predicate2) );
                    return vo;
                }

                throw new Exception("UpdateFirstBy<T,OtherEntity>: Can not Find Any Entity");
            });
        }

        public static Entity DeleteFirst(Expression<Func<Entity, bool>> predicate)
        {
            return ModifyContext(repo =>
            {
                var query = repo.FindBy(predicate);
                if (query.Any())
                    repo.Delete(query.First());
                else
                    throw new Exception("DeleteSingle: Can not Delete Any Entity");

                return query.First();
            });
        }

        private static T ModifyContext<T>(Func<IGenericRepository<Entity>,T> modify)
        {
            using (IUnitOfWork unitofWork = new UnitOfWorkFactory().GetUnitOfWork<DbContextSubType>())
            {
                T result =  modify(unitofWork.GetGenericRepository<Entity>());
                unitofWork.Save();
                return result;
            }
        }

        private static T ModifyContext<T,OtherEntity>(Func<IGenericRepository<Entity>, IGenericRepository<OtherEntity>, T> modify)
            where OtherEntity : class, new()
        {
            using (IUnitOfWork unitofWork = new UnitOfWorkFactory().GetUnitOfWork<DbContextSubType>())
            {
                T result = modify(unitofWork.GetGenericRepository<Entity>(), unitofWork.GetGenericRepository<OtherEntity>());
                unitofWork.Save();
                return result;
            }
        }

        private static T QueryContext<T>(Func<IGenericRepository<Entity>,T> query)
        {
            using (IUnitOfWork unitofWork = new UnitOfWorkFactory().GetUnitOfWork<DbContextSubType>())
            {
                return query( unitofWork.GetGenericRepository<Entity>() );
            }
        }

        public static void Update(Expression<Func<Entity, bool>> predicate, Action<Entity> modify)
        {
            ModifyContext(repo =>
            {
                var entities = repo.FindBy(predicate);
                foreach (var entity in entities)
                    modify(entity);

                return true;
            });
        }
    }
}
