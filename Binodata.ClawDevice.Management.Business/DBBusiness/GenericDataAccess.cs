using Binodata.IoT.Library.DBAccess.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.DBBusiness
{
    public class GenericDataAccess<T> : IDisposable where T : class
    {
        protected IGenericRepository<T> repo;

        protected IUnitOfWork unitOfWork;

        public GenericDataAccess(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
            repo = unitOfWork.GetGenericRepository<T>();
        }

        public void Add(T t)
        {
            repo.Add(t);
            unitOfWork.Save();
        }

        public void Add(List<T> listT)
        {

            foreach (var item in listT)
            {
                repo.Add(item);
            }
            unitOfWork.Save();
        }

        public void Update(T t)
        {
            repo.Edit(t);
            unitOfWork.Save();
        }

        public void Update(List<T> listT)
        {
            foreach (var item in listT)
            {
                repo.Edit(item);
            }
            unitOfWork.Save();
        }

        public void Delete(T t)
        {
            repo.Delete(t);
            unitOfWork.Save();
        }

        /// <summary>
        /// 搜尋查找條件
        /// </summary>
        /// <param name="expr"></param>
        /// <returns></returns>
        public IQueryable<T> QueryByCondition(Expression<Func<T, bool>> expr)
        {
            return repo.FindBy(expr);
        }

        public void Dispose()
        {
            if (unitOfWork != null)
            {
                unitOfWork.Dispose();
            }
        }
    }
}
