
namespace Binodata.Web.Common.Communicate
{
    public class EmailConfirmResponse : ResponseDTO<EmailConfirmResponse>
    {
        public string UserId { get; set; }
        public string Code { get; set; }
    }
}