using Foundation;
using Microsoft.Maui.Platforms.MacOS.Platform;

namespace AppKitHost;

[Register("AppKitHostDelegate")]
public class AppKitHostDelegate : MacOSMauiApplication
{
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
