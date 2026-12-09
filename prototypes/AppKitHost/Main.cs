using AppKit;

namespace AppKitHost;

public class MainClass
{
	static void Main(string[] args)
	{
		NSApplication.Init();
		NSApplication.SharedApplication.Delegate = new AppKitHostDelegate();
		NSApplication.Main(args);
	}
}
