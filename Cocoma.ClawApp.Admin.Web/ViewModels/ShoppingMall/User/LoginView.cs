using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.User
{
    public class LoginView
    {
        public string UserId { get; set; }
        public string Token { get; set; }
        public string Name { get; set; }
        public int CoinDeposit { get; set; }
        public int BallDeposit { get; set; }
    }
}