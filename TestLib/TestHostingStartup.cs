using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System.Runtime.Loader;

// 标记为 HostingStartup 程序集
[assembly: HostingStartup(typeof(TestLib.TestHostingStartup))]

namespace TestLib;

public class TestHostingStartup : IHostingStartup
{
    public void Configure(IWebHostBuilder builder)
    {
        // 观测点 1：记录 Configure 被调用，证明 TestLib 被成功加载为 HostingStartup
        Console.WriteLine("[TestLib.HostingStartup] Configure() invoked.");

        // 观测点 2：检查当前程序集归属的 ALC
        var currentAlc = AssemblyLoadContext.GetLoadContext(
            typeof(TestHostingStartup).Assembly);
        Console.WriteLine($"[TestLib.HostingStartup] Loaded in ALC: {currentAlc?.Name ?? "Default"}");
        Console.WriteLine($"[TestLib.HostingStartup] Is Default ALC: {currentAlc == AssemblyLoadContext.Default}");

        // 观测点 3：注册一个诊断中间件，验证 HostingStartup 注入是否生效
        builder.Configure(app =>
        {
            app.Use(async (ctx, next) =>
            {
                ctx.Response.Headers["X-HostingStartup"] = "TestLib-Injected";
                await next();
            });
        });

        Console.WriteLine("[TestLib.HostingStartup] Diagnostic middleware registered.");
    }
}