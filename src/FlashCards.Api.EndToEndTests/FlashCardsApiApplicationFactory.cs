//using System.Reflection;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.VisualStudio.TestPlatform.TestHost;
//using Microsoft.AspNetCore.Mvc.Testing;

//namespace FlashCards.Api.EndToEndTests;

//public class FlashCardsApiApplicationFactory : WebApplicationFactory<Program>
//{
//    protected override IHost CreateHost(IHostBuilder builder)
//    {
//        builder.ConfigureServices(collection =>
//        {
//            var controllerAssemblyName = typeof(Program).Assembly.FullName;
//            collection.AddMvc().AddApplicationPart(Assembly.Load(controllerAssemblyName));
//        });
//        return base.CreateHost(builder);
//    }
//}