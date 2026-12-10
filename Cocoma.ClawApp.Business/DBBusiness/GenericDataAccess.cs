using System;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Reflection;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Binodata.Libary.Utility;


namespace Cocoma.ClawApp.Business.DBBusiness
{
    public class GenericDataAccess<DbContextSubType, Entity>
                    where DbContextSubType : DbContext, new()
                    where Entity : class, new()
    {
        public static List<T> FindAll<T>()
            where T : new()
        {
            return Find<T>(m => true);
        }

        public static List<T> FindAll<T>(Expression<Func<Entity, T>> select)
        {
            return Find(m => true, select);
        }

        public static List<T> Find<T>(Expression<Func<Entity, bool>> predicate)
        where T : new()
        {
            return QueryContext(repo =>
            {
                List<Entity> entities = repo.FindBy(predicate).ToList();
                return AutoMapperInstance.ConvertListModel<Entity, T>(entities).ToList();
            });
        }

        public static List<T> Find<T>(Expression<Func<Entity, bool>> predicate, Expression<Func<Entity,T>> select)
        {
            return QueryContext(repo =>
            {
                return repo.FindBy(predicate).Select(select).ToList();
            });
        }

        /// <summary>
        ///  傳回分頁
        /// </summary>
        public static List<T> Page<T, Key>(Expression<Func<Entity, bool>> predicate, Expression<Func<Entity, Key>> order, int page, int pageSize, Expression<Func<Entity, T>> select)
        {
            return QueryContext( repo =>
            {
                return repo.FindBy(predicate).OrderBy(order).Skip( page * pageSize ).Take(pageSize).Select(select).ToList();
            });
        }

        public static bool Any(Expression<Func<Entity, bool>> predicate)
        {
            return QueryContext(repo =>
            {
                return repo.FindBy(predicate).Any();
            });
        }

        public static Entity First(Expression<Func<Entity, bool>> predicate)
        {
            return QueryContext(repo =>
            {
                var query = repo.FindBy(predicate);
                if (query.Any())
                    return query.First();
                else
                    throw new Exception("First<T>: Can not Find Any Entity");
            });
        }

        public static T First<T>(Expression<Func<Entity, bool>> predicate, Expression<Func<Entity, T>> select)
        {
            return QueryContext( repo =>
            {
                var query = repo.FindBy(predicate).Select(select);
                if (query.Any())
                    return query.First();
                else
                    throw new Exception("First<T>: Can not Find Any Entity");
            });
        }

        public static T First<T>(Expression<Func<Entity, bool>> predicate, Action<Entity, T> select=null)
            where T : new()
        {
            return QueryContext(repo =>
            {
                var query = repo.FindBy(predicate);
                if (query.Any())
                {
                    Entity entity = query.First();
                    T result = AutoMapperInstance.ConvertModel<Entity, T>(entity);

                    if (select != null)
                        select(entity, result);
                    return result;
                }
                throw new Exception("First<T>: Can not Find Any Entity");
            });
        }

        public static Dictionary<TKey,TElement> ToDictionary<TKey, TElement>(Func<Entity, TKey> keySelector, Func<Entity, TElement> elementSelector)
        {
            return QueryContext(repo =>
            {
                return repo.FindBy(m => true).ToList().ToDictionary(keySelector, elementSelector);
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

        public static T CreateBy<T, OtherEntity>(T vo, Expression<Func<OtherEntity, bool>> predicate, Action<Entity, IQueryable<OtherEntity>> modify)
            where OtherEntity : class, new()
        {
            return ModifyContext<T, OtherEntity>((repo, otherRepo) =>
            {
                var result = MapProperty.Mapping<Entity, T>(vo);
                modify(result, otherRepo.FindBy(predicate));
                repo.Add(result);
                return vo;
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

        public static T UpdateFirst<T>(Expression<Func<Entity, bool>> predicate, T vo, Action<Entity> select=null)
        {
            return ModifyContext( repo =>
            {
                var entities = repo.FindBy(predicate);
                if (entities.Any())
                {
                    Entity entity = entities.First();
                    entity.OverrideBy(vo);

                    if (select != null)
                        select(entity);
                    return vo;
                }
                throw new Exception("UpdateFirstBy: No Entity For Update");
            });
        }

        public static Entity UpdateFirstEntity(Expression<Func<Entity, bool>> predicate,  Action<Entity> modify)
        {
            return ModifyContext(repo =>
            {
                var entities = repo.FindBy(predicate);
                if (entities.Any())
                {
                    Entity entity = entities.First();
                    modify(entity);

                    return entity;
                }
                throw new Exception("UpdateFirstBy: No Entity For Update");
            });
        }

        public static void Update(Expression<Func<Entity, bool>> predicate, Action<Entity> modify)
        {
            ModifyContext(repo =>
            {
                var entities = repo.FindBy(predicate);
                foreach(var entity in entities)
                    modify(entity);

                return true;
            });
        }

        public static T ModifyContext<T>(Func<IGenericRepository<Entity>, T> modify)
        {
            using (IUnitOfWork unitofWork = new EFUnitOfWorkFactory().GetUnitOfWork<DbContextSubType>())
            {
                T result = modify(unitofWork.GetGenericRepository<Entity>());
                unitofWork.Save();
                return result;
            }
        }

        public static T ModifyContext<T, OtherEntity>(Func<IGenericRepository<Entity>, IGenericRepository<OtherEntity>, T> modify)
            where OtherEntity : class, new()
        {
            using (IUnitOfWork unitofWork = new EFUnitOfWorkFactory().GetUnitOfWork<DbContextSubType>())
            {
                T result = modify(unitofWork.GetGenericRepository<Entity>(), unitofWork.GetGenericRepository<OtherEntity>());
                unitofWork.Save();
                return result;
            }
        }

        /// <summary>
        /// query data model
        /// </summary>
        /// <typeparam name="T">DB Data model type</typeparam>
        /// <param name="query">query db</param>
        /// <returns></returns>
        public static T QueryContext<T>(Func<IGenericRepository<Entity>, T> query)
        {
            using (IUnitOfWork unitofWork = new EFUnitOfWorkFactory().GetUnitOfWork<DbContextSubType>())
            {
                return query(unitofWork.GetGenericRepository<Entity>());
            }
        }
    }
}
