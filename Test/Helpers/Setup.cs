using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using minimal_api.Dominio.Interfaces;
using Test.Mocks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using minimal_api.infraestrutura.Interfaces; // Adicione este using para HttpClient

namespace Test.Helpers;

[TestClass] // Adicione o atributo [TestClass] aqui se este for o arquivo de setup
public class Setup
{
    public const string PORT = "5001";
    public static TestContext testContext = default!;
    public static WebApplicationFactory<Program> http = default!;
    public static HttpClient client = default!;

    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        Setup.testContext = testContext;

        // Crie uma instância da WebApplicationFactory fornecida pelo pacote
        Setup.http = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("https_port", Setup.PORT).UseEnvironment("Testing");

                builder.ConfigureServices(services =>
                {
                    services.AddScoped<IAdministradorServico, AdministradorServicoMock>();
                });

            });
        Setup.client = Setup.http.CreateClient();
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        Setup.http.Dispose();
    }
}