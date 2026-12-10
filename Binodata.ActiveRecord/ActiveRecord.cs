using System;
using System.Linq;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq.Expressions;
using Binodata.Libary.Utility;

namespace Binodata.ActiveRecord
{
    public class ActiveRecord<DbContextSubType, Model>
                where DbContextSubType : DbContext, new()
                where Model : class, new()
    {
        /// <summary>
        ///  通用的群集搜尋函式,所有群集搜尋函式的基礎,適用於需要效率的複雜搜尋,或開發新的搜尋函式時的前期版本
        /// </summary>
        public static VOptional<IEnumerable<T>> FindBy<T>(Func<DbSet<Model>, IEnumerable<T>> select)
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.QueryNoException(() => select(dbSet));
            });
        }
        
        /// <summary>
        ///  傳回符合表示式的Entity
        /// </summary>
        public static VOptional<IEnumerable<Model>> FindByPredicate(Expression<Func<Model, bool>> predicate)
        {
            return FindBy(dbSet =>
            {
                return dbSet.AsQueryable().Where(predicate).Select( entity => entity ).ToList();
            });
        }

        /// <summary>
        ///  傳回符合表示式的Entity,並利用反射方法將所有Entity屬性對映成T
        /// </summary>
        public static VOptional< IEnumerable<T>> FindByPredicate<T>(Expression<Func<Model, bool>> predicate)
               where T : new()
        {
            return FindBy( dbSet =>
            {
                var query = dbSet.AsQueryable().Where(predicate).Select(entity => entity);
                return MapProperty.MapAll<T, Model>(query.ToList());
            });
        }

        /// <summary>
        ///  傳回符合表示式的Entity,並使用selector映射所有Entity
        /// </summary>
        public static VOptional<IEnumerable<T>> FindAndSelect<T>(Expression<Func<Model, bool>> predicate, Expression<Func<Model,T>> selector)
        {
            return FindBy(dbSet =>
            {
                return dbSet.AsQueryable().Where(predicate).Select(selector).ToList();
            });
        }

        /// <summary>
        ///  傳回Table所有Entity元素
        /// </summary>
        public static VOptional<IEnumerable<Model>> FindAll()
        {
            return FindBy( (dbSet) =>
            {
                return ( from model in dbSet.ToList() select model ).ToList();
            });
        }

        /// <summary>
        ///  傳回Table所有元素,並利用反射方法將所有Entity屬性對映成T
        /// </summary>
        public static VOptional<List<T>> FindAll<T>()
            where T : new()
        {
            return FindAll<T>(t => t);
        }



        /// <summary>
        ///  傳回Table所有元素,差別在於會利用反射方法將所有Entity屬性對映成T,而且會提供一次機會來修改傳回的T屬性
        /// </summary>
        public static VOptional<List<T>> FindAll<T>(Func<T,T> overrideMethod)
            where T : new()
        {
            VOptional<IEnumerable<Model>> models = FindAll();
            if (models)
                return VOptional<List<T>>.Ok((from model in models.Value select overrideMethod(MapProperty.Mapping<T, Model>(model))).ToList());
            else
                return VOptional<List<T>>.Error(models.ErrorMessage);
        }

        /// <summary>
        ///  傳回分頁
        /// </summary>
        public static VOptional<IEnumerable<Model>> Page<Key>(int page, int PageSize, Expression<Func<Model, Key>> order)
        {
            return FindBy(dbSet =>
            {
                var query = dbSet.AsQueryable().OrderBy(order).Skip(page * PageSize).Take(PageSize);
                return query.ToList();
            });
        }

        /// <summary>
        ///  傳回分頁,與上面不同之處在於,差別在於會利用反射方法將所有Entity屬性對映成T
        /// </summary>
        public static VOptional<IEnumerable<T>> Page<T, Key>(int page, int PageSize, Expression<Func<Model, Key>> order, T placeHolder)
             where T : new()
        {
            return FindBy(dbSet =>
            {
                var query = dbSet.AsQueryable().OrderBy(order).Skip(page * PageSize).Take(PageSize);
                return MapProperty.MapAll<T, Model>(query.ToList());
            });
        }

        /// <summary>
        ///  可利用 ( entity => entity.attr == "something" ) 等表示式搜尋是否有符合條件的元素
        /// </summary>
        public static VOptional<bool> Any(Expression<Func<Model, bool>> predicate)
        {
            return Find(dbSet =>
            {
                return dbSet.AsQueryable().Any(predicate);
            });
        }

        /// <summary>
        ///  通用的單體搜尋函式,所有其餘單體搜尋函式的基礎,適用於需要效率的複雜搜尋
        /// </summary>
        public static VOptional<T> Find<T>(Func<DbSet<Model>,T> select)
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.QueryNoException(() => select(dbSet));
            });
        }

        /// <summary>
        ///  傳回符合主鍵值的Entity
        /// </summary>
        public static VOptional<Model> Find(int id)
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.QueryNoException(() =>
                {
                    return dbSet.Find(id);
                });
            });
        }



        /// <summary>
        ///  傳回符合主鍵值的Entity,差別在於會利用反射方法將Entity屬性對映成T
        /// </summary>
        public static VOptional<T> Find<T>(int id)
            where T : new()
        {
            return MapOptional<T>(Find(id), t => t);
        }
        
        /// <summary>
        ///  傳回符合主鍵值的Entity,差別外界可利用傳入的select函式將Entity屬性對映成T
        /// </summary>
        public static VOptional<T> Find<T>( int id, Func<Model,T> select) 
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.QueryNoException(() =>
                {
                    Model model = dbSet.Find(id);
                    return select(model);
                });
            });
        }


        /// <summary>
        ///  可利用 ( entity => entity.attr == "something" ) 等表示式搜尋符合的單體
        /// </summary>
        public static VOptional<Model> Single(Expression<Func<Model, bool>> predicate)
        {
            return Find( dbSet =>
            {
                return dbSet.Single(predicate);
            });
        }

        /// <summary>
        ///  可利用 ( entity => entity.attr == "something" ) 等表示式搜尋符合的單體,並利用反射方法將Entity屬性對映成T
        /// </summary>
        public static VOptional<T> Single<T>(Expression<Func<Model, bool>> predicate)
            where T : new()
        {
            return Find( dbSet =>
            {
                var entity = dbSet.Single(predicate);
                return MapProperty.Mapping<T,Model>(entity);
            });
        }

        /// <summary>
        /// 計算符合predicate的元素數目
        /// </summary>
        public static VOptional<int> Count(Expression<Func<Model, bool>> predicate)
        {
            return Find(dbSet =>
            {
                return dbSet.AsQueryable().Where(predicate).Count();
            });
        }

        /// <summary>
        /// 找出最大值
        /// </summary>
        public static VOptional<Property> Max<Property>(Expression<Func<Model,Property>> selector)
        {
            return Find(dbSet =>
            {
                return dbSet.AsQueryable().Max(selector);
            });
        }

        /// <summary>
        /// 找出符合條件的最大值
        /// </summary>
        public static VOptional<Property> Max<Property>(Expression<Func<Model, bool>> predicate, Expression<Func<Model, Property>> selector)
        {
            return Find(dbSet =>
            {
                return dbSet.AsQueryable().Where(predicate).Max(selector);
            });
        }

        /// <summary>
        ///  修改指定id的Entity元素
        /// </summary>
        public static VOptional<Model> Update( int id, Action<Model> modify)
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.SaveNoException(() =>
                {
                    Model model = dbSet.Find(id);
                    modify( model );
                    return model;
                });
            });
        }



        /// <summary>
        ///  利用傳入的Value Object來修改指定id的Entity元素,可以使用匿名類別來指定修改哪些屬性
        /// </summary>
        public static VOptional<T> Update<T>(int id, T vo)
        {
            VOptional<Model> result = Update( id, model => model.OverrideBy(vo));
            if (result)
                return VOptional<T>.Ok(vo);
            else
                return VOptional<T>.Error(result.ErrorMessage);
        }


        /// <summary>
        ///  修改符合表示式的Entity元素
        /// </summary>
        public static VOptional<Model> Update(Expression<Func<Model, bool>> predicate, Action<Model> modify)
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.SaveNoException(() =>
                {
                    Model model = dbSet.Single(predicate);
                    modify(model);
                    return model;
                });
            });
        }

        /// <summary>
        ///  利用傳入的Value Object來修改符合表示式的Entity元素,可以使用匿名類別來指定修改哪些屬性
        /// </summary>
        public static VOptional<Model> Update<T>(Expression<Func<Model, bool>> predicate, T vo)
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.SaveNoException(() =>
                {
                    Model model = dbSet.Single(predicate);
                    model.OverrideBy(vo);
                    return model;
                });
            });
        }

        /// <summary>
        ///  新增新的Entity
        /// </summary>
        public static VOptional<Model> Create(Model model)
        {
            return Create(model, m => { });
        }

        /// <summary>
        ///  Create 允許例外版本
        /// </summary>
        public static Model Create_T(Model model)
        {
            return Create_T(model, (c,m) => { });
        }


        /// <summary>
        ///  利用傳入的Value Object新增新的Entity
        /// </summary>
        public static VOptional<T> Create<T>(T vo)
        {
            return Create(vo, m => { });
        }

        /// <summary>
        ///  Create 允許例外版本
        /// </summary>
        public static T Create_T<T>(T vo, Action<DbContext, Model> modify=null)
        {
            Create_T(MapProperty.Mapping<Model, T>(vo), modify == null ? (c,m) => { } : modify );
            return vo;
        }

        /// <summary>
        ///  新增新的Entity,並可利用外界提供的modify函式,來建造複雜屬性,如關聯屬性
        ///  CreateThrow, CreateThrow為允許丟出例外版
        /// </summary>
        public static VOptional<Model> Create(Model model, Action<Model> modify)
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.SaveNoException(() =>
                {
                    Model result = dbSet.Add(model);
                    modify(result);
                    return result;
                });
            });
        }



        /// <summary>
        ///  利用傳入的Value Object新增新的Entity,並可利用外界提供的modify函式,來建造複雜屬性,如關聯屬性
        /// </summary>
        public static VOptional<T> Create<T>(T vo, Action<Model> modify)
        {
            VOptional<Model> result = Create(MapProperty.Mapping<Model, T>(vo), modify);
            if (result)
                return VOptional<T>.Ok(vo);
            else
                return VOptional<T>.Error(result.ErrorMessage);
        }


        /// <summary>
        ///  刪除Entity函式,未來會新增條件刪除,和群集刪除
        /// </summary>
        public static VOptional<Model> Delete(int id)
        {
            return ExecuteContext((dbContext, dbSet) =>
            {
                return dbContext.SaveNoException(() =>
                {
                    return dbSet.Remove(dbSet.Find(id));
                 });
            });
        }

        public static VOptional<T> Delete<T>(int id)
            where T : new()
        {
            return MapOptional<T>( Delete(id), t => t );
        }

        /// <summary>
        ///  一些輔助函式
        /// </summary>
        private static VOptional<T> MapOptional<T>(VOptional<Model> optional, Func<T, T> _override)
            where T : new()
        {
            if (optional)
                return VOptional<T>.Ok(_override( MapProperty.Mapping<T, Model>(optional.Value) ) );
            else
                return VOptional<T>.Error(optional.ErrorMessage);
        }
        
        private static VOptional<T> ExecuteContext<T>( Func<DbContext, DbSet<Model>, VOptional<T>> func)
        {
            using (DbContextSubType db = new DbContextSubType())
            {
                if( db.Set<Model>()!=null )
                    return func(db, db.Set<Model>());
            }

            return VOptional<T>.Error("Template parmeter T Is Not Entity Type,You Must Pass Entity Type");
        }
    }

    public class ActiveRecordT<DbContextSubType, Entity>
        where DbContextSubType : DbContext, new()
        where Entity : class, new()
    {
        public static List<T> Find<T>(Expression<Func<Entity, bool>> predicate)
            where T : new()
        {
            return QueryContext((context, dbSet) =>
            {

                return (from entity in dbSet.Where(predicate).ToList()
                        select MapProperty.Mapping<T, Entity>(entity)).ToList();

            }).ToList();
        }

        public static List<T> FindAll<T>()
            where T : new()
        {
            return Find<T>(m => true);
        }

        public static T Single<T>(Expression<Func<Entity, bool>> predicate, Action<DbContext, Entity, T> modify = null)
            where T : new()
        {
            return QueryContext((context, dbSet) =>
            {
                var entity = dbSet.Single(predicate);
                var result = MapProperty.Mapping<T, Entity>(entity);
                if (modify != null)
                    modify(context, entity, result);

                return result;
            });
        }

        public static bool Any(Expression<Func<Entity, bool>> predicate)
        {
            return QueryContext((context, dbSet) =>
            {
                return dbSet.Any(predicate);
            });
        }

        public static Entity Create<T>(T vo, Action<Entity> modify = null)
        {
            return ModifyContext((dbContext, dbSet) =>
            {
                var entity = MapProperty.Mapping<Entity, T>(vo);
                if (modify != null)
                    modify(entity);

                return dbSet.Add(entity);
            });
        }


        public static T UpdateFirstBy<T>(Expression<Func<Entity, bool>> predicate, T vo, Action<DbContext, Entity> modify = null)
        {
            return ModifyContext((dbContext, dbSet) =>
            {
                var entities = dbSet.Where(predicate);
                if (entities.Any())
                {
                    entities.First().OverrideBy(vo);
                    if (modify != null)
                        modify(dbContext, entities.First());

                    return vo;
                }

                throw new Exception("UpdateFirstBy: No Entity For Update");
            });
        }

        public static Entity DeleteFirst(Expression<Func<Entity, bool>> predicate)
        {
            return ModifyContext((dbContext, dbSet) =>
            {
                var query = dbSet.Where(predicate);
                dbSet.Remove(query.First());

                return query.First();
            });
        }

        public static int Delete(Expression<Func<Entity, bool>> predicate)
        {
            return ModifyContext((dbContext, dbSet) =>
            {
                var query = dbSet.Where(predicate);
                dbSet.RemoveRange( query.AsEnumerable() );

                return query.Count();
            });
        }

        public static T Update_T<T>(object Id, T vo, Action<DbContext, Entity> modify = null)
        {
            Entity result = Update_T(Id, (context, model) =>
            {

                model.OverrideBy(vo);
                if (modify != null)
                    modify(context, model);
            });
            return vo;
        }

        public static Entity Create_T(Entity model, Action<DbContext, Entity> modify)
        {
            return QueryContext((dbContext, dbSet) =>
            {
                Entity result = dbSet.Add(model);
                modify(dbContext, result);
                dbContext.SaveChanges();
                return result;
            });
        }

        public static Entity Update_T(object Id, Action<DbContext, Entity> modify)
        {
            return QueryContext((dbContext, dbSet) =>
            {
                Entity model = dbSet.Find(Id);
                modify(dbContext, model);
                dbContext.SaveChanges();
                return model;
            });
        }

        public static T Single_T<T>(Expression<Func<Entity, bool>> predicate, Action<Entity, T> _override = null)
            where T : new()
        {
            return QueryContext((dbContext, dbSet) =>
            {
                var entity = dbSet.Single(predicate);
                var result = MapProperty.Mapping<T, Entity>(entity);

                if (_override != null)
                    _override(entity, result);
                return result;
            });
        }

        public static Entity Find_T(object id)
        {
            return QueryContext((dbContext, dbSet) =>
            {
                return dbSet.Find(id);
            });
        }

        public static T Find_T<T>(object id)
            where T : new()
        {
            return MapProperty.Mapping<T, Entity>(Find_T(id));
        }


        public static IEnumerable<T> FindBy_T<T>(Func<DbSet<Entity>, IEnumerable<T>> select)
        {
            return QueryContext((dbContext, dbSet) => select(dbSet));
        }


        public static IEnumerable<T> FindAndSelect_T<T>(Expression<Func<Entity, bool>> predicate, Expression<Func<Entity, T>> selector)
        {
            return FindBy_T(dbSet =>
            {
                return dbSet.AsQueryable().Where(predicate).Select(selector).ToList();
            });
        }

        private static T ModifyContext<T>(Func<DbContext, DbSet<Entity>, T> func)
        {
            using (DbContextSubType db = new DbContextSubType())
            {
                if (db.Set<Entity>() != null)
                {
                    T result = func(db, db.Set<Entity>());
                    db.SaveChanges();
                    return result;
                }
            }

            throw new Exception("Template parmeter T Is Not Entity Type,You Must Pass Entity Type");
        }

        private static T QueryContext<T>(Func<DbContext, DbSet<Entity>, T> func)
        {
            using (DbContextSubType db = new DbContextSubType())
            {
                if (db.Set<Entity>() != null)
                    return func(db, db.Set<Entity>());
            }

            throw new Exception("Template parmeter T Is Not Entity Type,You Must Pass Entity Type");
        }
    }

}

