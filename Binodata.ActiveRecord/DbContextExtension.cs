using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using Binodata.Libary.Utility;

namespace Binodata.ActiveRecord
{
    public static class DbContextExtension
    {
        public static VOptional<T> QueryNoException<T>(this DbContext dbContext, Func<T> query)
        {
            try
            {
                if (dbContext == null)
                    return VOptional<T>.Error("dbContext is null");
                else
                    return VOptional<T>.Ok( query() );
            }
            catch (DbEntityValidationException ex)
            {
                return VOptional<T>.Error(ex.Message +"---type=" + "DbEntityValidationException");
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return VOptional<T>.Error(ex.Message + "---type=" + "DbUpdateConcurrencyException");
            }
            catch (DbUpdateException ex)
            {
                return VOptional<T>.Error(ex.Message + "---type=" + "DbUpdateException --- " + ex.StackTrace);
            }
            catch (NotSupportedException ex)
            {
                return VOptional<T>.Error(ex.Message + "---type=" + "NotSupportedException");
            }
            catch (ObjectDisposedException ex)
            {
                return VOptional<T>.Error(ex.Message + "---type=" + "ObjectDisposedException");
            }
            catch (Exception ex)
            {
                return VOptional<T>.Error(ex.Message + "---type=" + "Exception");
            }
        }

        public static VOptional<T> SaveNoException<T>(this DbContext dbContext, Func<T> modify)
        {
            return dbContext.QueryNoException(() =>
            {
                T result = modify();
                dbContext.SaveChanges();
                return result;
            });
        }
    }
}
