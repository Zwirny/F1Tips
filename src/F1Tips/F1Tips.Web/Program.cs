using F1Tips.Web.Serivces;
using F1Tips.Web.Serivces.Abstract;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace F1Tips.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5043") });
        builder.Services.AddScoped<IAuthService, AuthService>();

        await builder.Build().RunAsync();
    }
}
