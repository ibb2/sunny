using AppKit;
using Microsoft.Maui.Platforms.MacOS.Platform;

namespace AppKitHost;

public class App : Application
{
	protected override Window CreateWindow(IActivationState? activationState)
	{
		var library = new MainPage();
		var sidebar = new FlyoutPage
		{
			Flyout = new ContentPage { Title = "Collections" },
			Detail = library,
			FlyoutLayoutBehavior = FlyoutLayoutBehavior.Split,
			IsPresented = true,
		};

		var all = new MacOSSidebarItem { Title = "All books", SystemImage = "books.vertical" };
		MacOSFlyoutPage.SetUseNativeSidebar(sidebar, true);
		MacOSFlyoutPage.SetSidebarItems(sidebar,
		[
			new MacOSSidebarItem
			{
				Title = "Library",
				Children =
				[
					all,
					new() { Title = "Architecture", SystemImage = "building.columns", Tag = "Architecture" },
					new() { Title = "Design", SystemImage = "pencil.and.ruler", Tag = "Design" },
					new() { Title = "Nature", SystemImage = "leaf", Tag = "Nature" },
				],
			},
		]);
		MacOSFlyoutPage.SetSidebarSelectionChanged(sidebar, item => library.ShowCollection(item.Tag as string));
		MacOSFlyoutPage.SetSelectedItem(sidebar, all);

		var window = new Window(sidebar)
		{
			Title = "Library Browser",
			Width = 980,
			Height = 680,
			MinimumWidth = 680,
			MinimumHeight = 420,
		};
		MacOSWindow.SetTitlebarStyle(window, MacOSTitlebarStyle.Unified);
		window.Created += (_, _) =>
		{
			if (window.Handler?.PlatformView is NSWindow
				{ ContentViewController: NSSplitViewController split } && split.SplitViewItems.Length > 0)
				split.SplitViewItems[0].CanCollapse = true;
		};
		return window;
	}
}
