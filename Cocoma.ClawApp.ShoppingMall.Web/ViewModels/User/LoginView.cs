using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels.User
{
    public class LoginView
    {
        public string UserId { get; set; }
        public string Token { get; set; }
        public string Name { get; set; }
        public string Os { get; set; }
        public int CoinDeposit { get; set; }
        public int BallDeposit { get; set; }
       
    }
}