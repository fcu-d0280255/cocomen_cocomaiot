using System.Net.Http;


namespace Cocoma.ClawApp.WebApi.Models
{
    public class UserInfoModel
    {
        public string Phone { get; set; }
        public int Count { get; set; }

        public UserInfoModel(HttpRequestMessage Request)
        {
            object phone;
            if( Request.Properties.TryGetValue("phone", out phone) )
                Phone = phone.ToString();

            object count;
            if( Request.Properties.TryGetValue("count", out count) )
                Count = (int)count;
        }
    }
}