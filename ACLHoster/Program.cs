using System.Reflection;
using System.Runtime.Loader;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

// 1. 在 Default ALC 中启动第一个 WebHost
Console.WriteLine("[ConsoleApp] Starting first web host...");
var mainHost = Host.CreateDefaultBuilder(args)
    .ConfigureWebHostDefaults(webBuilder =>
    {
        webBuilder.UseUrls("http://localhost:5001");
        webBuilder.Configure(app => app.Run(async ctx =>
            await ctx.Response.WriteAsync("Hello from main host!")));
    })
    .Build();
await mainHost.StartAsync();
Console.WriteLine("[ConsoleApp] First host listening on http://localhost:5001");

// 2. 通过自定义 ALC 加载插件程序集
var pluginPath = Path.Combine(
    AppContext.BaseDirectory, "Plugins", "TestLib.dll");
var alc = new CustomAssemblyLoadContext(pluginPath);
var asm = alc.LoadFromAssemblyPath(pluginPath);

// 验证隔离：TestLib 不在 Default ALC 中
Console.WriteLine($"[ConsoleApp] TestLib in Default ALC: " +
    $"{AssemblyLoadContext.Default.Assemblies.Any(a => a.GetName().Name == "TestLib")}");
// 输出: False

// 3. 调用插件初始化方法
asm.GetType("TestLib.Initializer")!
   .GetMethod("Initialize")!
   .Invoke(null, null);

Console.WriteLine("Press ENTER to shut down...");
Console.ReadLine();
await mainHost.StopAsync();

// 自定义 ALC：仅加载 Plugins 目录下的程序集，其余交给 Default ALC
internal sealed class CustomAssemblyLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;

    public CustomAssemblyLoadContext(string pluginDir) : base(isCollectible: true)
    {
        _resolver = new AssemblyDependencyResolver(pluginDir);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        var path = _resolver.ResolveAssemblyToPath(assemblyName);
        return path is not null ? LoadFromAssemblyPath(path) : null;
    }
}