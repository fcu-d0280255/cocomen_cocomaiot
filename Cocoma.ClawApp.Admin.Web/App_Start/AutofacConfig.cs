using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Configuration;
using System.Web.Http;
using System.Web.Mvc;
using Cocoma.Member.Entities;
using Binodata.IoT.Cocoma.Entities.EF;
using Autofac;
using Autofac.Integration.Mvc;
using Autofac.Integration.WebApi;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.DataProtection;
using Owin;

namespace Cocoma.ClawApp.Admin.Web
{
    public class AutofacConfig
    {
        public static void Bootstrapper(IAppBuilder app, HttpConfiguration config)
        {
            // 容器建立者
            var builder = new ContainerBuilder();

            // 註冊DbContextFactory
            //var connectionString = WebConfigurationManager.ConnectionStrings["SmartCurator"].ConnectionString;

            builder.RegisterType<COCOMA_MEMBER_DBEntities>().AsSelf().InstancePerRequest();
            builder.RegisterType<BINODATA_IOT_COCOMAEntities>().AsSelf().InstancePerRequest();

            // 註冊 Identity2 相關            
            //builder.RegisterType<ApplicationUser>().As<IUserStore<ApplicationUser>>().InstancePerRequest();
            //builder.RegisterType<ApplicationUserManager>().AsSelf().InstancePerRequest();
            //builder.RegisterType<ApplicationSignInManager>().AsSelf().InstancePerRequest();
            builder.Register<IAuthenticationManager>(c => HttpContext.Current.GetOwinContext().Authentication).InstancePerRequest();
            builder.Register<IDataProtectionProvider>(c => app.GetDataProtectionProvider()).InstancePerRequest();

            // 註冊Controllers
            builder.RegisterControllers(typeof(MvcApplication).Assembly);
            builder.RegisterApiControllers(typeof(MvcApplication).Assembly);

            // 註冊 Repository UnitOfWork
            //builder.RegisterGeneric(typeof(Dal.GenericRepository<>))
            //    .As(typeof(Dal.Interface.IRepository<>));

            //// 註冊Services
            var services = Assembly.Load("Cocoma.ClawApp.Services");
            builder.RegisterAssemblyTypes(services).AsImplementedInterfaces();
            //builder.RegisterAssemblyTypes(services)
            //       .Where(t => t.Name.EndsWith("Service"))
            //       .AsImplementedInterfaces();

            builder.RegisterFilterProvider();

            // 建立容器
            var container = builder.Build();


            // 解析容器內的型別
            var resolverApi = new AutofacWebApiDependencyResolver(container);
            // 建立相依解析器
            GlobalConfiguration.Configuration.DependencyResolver = resolverApi;

            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));

            // OWIN MVC SETUP:

            // Register the Autofac middleware FIRST, then the Autofac MVC middleware.
            app.UseAutofacMiddleware(container);
            app.UseAutofacWebApi(config);
            app.UseWebApi(config);

        }
    }
}