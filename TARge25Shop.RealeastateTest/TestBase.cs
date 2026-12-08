using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using TARge25Shop.RealeastateTest.Macros;
using TARge25Shop.RealeastateTest.Mock;


namespace TARge25Shop.RealeastateTest
{
    public abstract class TestBase
    {
        protected IServiceProvider ServiceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }
        public virtual void SetupServices(ServiceCollection services)
        {
            //services.AddScoped<ISpaceshipServices, SpaceshipServices>();
            //services.AddScoped<IKindergartenServices, KindergartenServices>();
            services.AddScoped<IRealEstateServices, RealEstateServices>();
            services.AddScoped<IFileServices, FileServices>();
            services.AddScoped<IHostEnvironment, MockIHostEnvironment>();

            services.AddDbContext<TARge25ShopContext>(
                x =>
                {
                    x.UseInMemoryDatabase("TEST");
                    x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
                }
                );

        RegisterMacros(services);
        }
        public void Dispose()
        {

        }

        protected T Svc<T>()
        {
            return ServiceProvider.GetService<T>();
        }

        
        private void RegisterMacros(ServiceCollection services)
        {
            var macroBaseType = typeof(IMacros); //this is error, gud

            var macros = macroBaseType.Assembly.GetTypes()
                .Where(t => macroBaseType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            foreach (var macro in macros)
            {
                services.AddSingleton(macro);
            }
        }

    }
}
