using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Cocoma.ClawApp.Business.ViewModels.Mall.User
{
    public class TokenLoginRequest
    {
        public string Phone { get; set; }
        public string Token { get; set; }
        public string Os { get; set; }
    }
}