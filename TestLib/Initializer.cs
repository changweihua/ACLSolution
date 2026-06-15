namespace TestLib;

public static class Initializer
{
    public static void Initialize()
    {
        Console.WriteLine("[TestLib] Called from custom ALC context.");

        // 模拟被注入到环境变量的场景
        Environment.SetEnvironmentVariable(
            "ASPNETCORE_HOSTINGSTARTUPASSEMBLIES", "TestLib");

        var host = Host.CreateDefaultBuilder()
            .ConfigureWebHostDefaults(webBuilder =>
            {
                // 在 Assembly.Load 发生之前就排除 TestLib
                webBuilder.UseSetting(
                    WebHostDefaults.HostingStartupExcludeAssembliesKey,
                    "TestLib");

                webBuilder.UseUrls("http://localhost:5002");
                webBuilder.Configure(app => app.Run(async ctx =>
                    await ctx.Response.WriteAsync("Hello from inner host!")));
            })
            .Build();

        host.Start();
        Console.WriteLine("[TestLib] Inner host started on http://localhost:5002");
    }
}