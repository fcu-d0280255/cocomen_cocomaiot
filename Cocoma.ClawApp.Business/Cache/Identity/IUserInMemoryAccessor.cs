using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Cache.Identity
{
    public interface IUserInMemoryAccessor
    {
        UserInfo Get();
    }


    public class UserCookieAccessor : IUserInMemoryAccessor
    {
        private UserInfo info = new UserInfo();

        /// <summary>
        /// 取得登入資料
        /// Layer, ClientId 有Null的問題未解
        /// </summary>
        /// <param name="model"></param>
        public UserCookieAccessor(UserInfo model)
        {
            info = model;
        }

        public UserInfo Get()
        {
            return info;
        }
    }
}
