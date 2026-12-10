using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;


namespace Binodata.Web.Auth.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit http://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }

        public string NickName { get; set; }
        public string Log { get; set; }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("AuthConnection", throwIfV1Schema: false)
        {
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public virtual DbSet<OTPVerify> OTPVerifies { get; set; }
        public virtual DbSet<JsonWebToken> JsonWebTokens { get; set; }
    }



    public class OTPVerify
    {
        [Key]
        public int Id { get; set; }
        public string ActiveCode { get; set; }
        public string EigenValue { get; set; }
        public int ErrorCount { get; set; }
        public long CreatedTime { get; set; }
    }

    public partial class JsonWebToken
    {
        [Key]
        public int Id { get; set; }
        public string EigenValue { get; set; }
        public byte[] SecretKey { get; set; }
        public string Token { get; set; }
    }
}