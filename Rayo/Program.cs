using System;
using Avalonia;

namespace Rayo;

internal class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
    {
        var builder = AppBuilder.Configure<App>();

#if ANDROID
        // En Android NO se usa UsePlatformDetect
        return builder;
#else
        // En Windows/Desktop SÍ se usa UsePlatformDetect
        return builder.UsePlatformDetect();
#endif
    }
}