using BlazorApp1.Components;
using BlazorApp1.Services;

namespace BlazorApp1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddServerSideBlazor()
                .AddHubOptions(o => {
                    o.ClientTimeoutInterval = TimeSpan.FromMinutes(5);
                    o.HandshakeTimeout = TimeSpan.FromMinutes(2);
                    o.KeepAliveInterval = TimeSpan.FromMinutes(2);
                });

            builder.Services.Configure<Microsoft.AspNetCore.Components.Server.CircuitOptions>(o => {
                o.JSInteropDefaultCallTimeout = TimeSpan.FromMinutes(5);
            });

            // ── Config Azure Document Intelligence + Grok ──────────────────
            builder.Services.Configure<AzureSettings>(builder.Configuration.GetSection("AzureSettings"));
            builder.Services.Configure<GroqSettings>(builder.Configuration.GetSection("GroqSettings"));

            // ── HttpClient pour InvoiceService (appels Grok) ───────────────
            builder.Services.AddHttpClient<InvoiceService>(client => {
                client.Timeout = TimeSpan.FromMinutes(5);
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStatusCodePagesWithReExecute("/not-found", "?code={0}");
            app.MapStaticAssets();
            app.UseAntiforgery();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}