using InstagramUnfollower.Configuration;
using InstagramUnfollower.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                var env = context.HostingEnvironment;
                config.SetBasePath(env.ContentRootPath);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                config.AddEnvironmentVariables(prefix: "IGUNF_");
            })
            .ConfigureServices((context, services) =>
            {
                services.Configure<AppSettings>(context.Configuration);

                services.AddHttpClient<InstagramUnfollowerService>((provider, client) =>
                {
                    var cfg = provider.GetRequiredService<IOptions<AppSettings>>().Value;
                    if (!string.IsNullOrWhiteSpace(cfg.UserAgent)) client.DefaultRequestHeaders.Add("User-Agent", cfg.UserAgent);
                    if (!string.IsNullOrWhiteSpace(cfg.CsrfToken)) client.DefaultRequestHeaders.Add("X-CSRFToken", cfg.CsrfToken);
                    if (!string.IsNullOrWhiteSpace(cfg.IgAppId)) client.DefaultRequestHeaders.Add("X-IG-App-ID", cfg.IgAppId);
                    if (!string.IsNullOrWhiteSpace(cfg.XInstagramAjax)) client.DefaultRequestHeaders.Add("X-Instagram-AJAX", cfg.XInstagramAjax);
                    if (!string.IsNullOrWhiteSpace(cfg.Origin)) client.DefaultRequestHeaders.Add("Origin", cfg.Origin);
                    if (!string.IsNullOrWhiteSpace(cfg.Referer)) client.DefaultRequestHeaders.Add("Referer", cfg.Referer);
                });

                services.AddTransient<IUnfollowService, InstagramUnfollowerService>();
            })
            .Build();

        var settings = host.Services.GetRequiredService<IOptions<AppSettings>>().Value;
        if (string.IsNullOrWhiteSpace(settings.CsrfToken) ||
            string.IsNullOrWhiteSpace(settings.SessionId) ||
            string.IsNullOrWhiteSpace(settings.DsUserId))
        {
            Console.Error.WriteLine("Missing CsrfToken/SessionId/DsUserId in configuration.");
            return;
        }

        var env = host.Services.GetRequiredService<IHostEnvironment>();
        var resolvedInputPath = ResolvePath(settings.InputJsonPath, env.ContentRootPath);
        if (!File.Exists(resolvedInputPath))
        {
            Console.Error.WriteLine($"Input JSON not found: {resolvedInputPath}");
            return;
        }

        var unfollower = host.Services.GetRequiredService<IUnfollowService>();
        Console.WriteLine("Starting unfollow process...");
        await unfollower.ProcessUnfollowList(resolvedInputPath);
        Console.WriteLine("Process completed. Check the output files for results.");
    }

    private static string ResolvePath(string path, string contentRoot)
    {
        if (string.IsNullOrWhiteSpace(path)) return path;
        if (Path.IsPathRooted(path)) return path;

        // Prefer walking up to find repo-level relative paths (avoids bin/* resolution)
        var current = new DirectoryInfo(contentRoot);
        while (current != null)
        {
            var candidate = Path.Combine(current.FullName, path);
            if (File.Exists(candidate)) return candidate;
            current = current.Parent;
        }

        // Fallback to content root
        var fallback = Path.Combine(contentRoot, path);
        if (File.Exists(fallback)) return fallback;

        return Path.GetFullPath(Path.Combine(contentRoot, path));
    }
}


