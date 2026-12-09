using Microsoft.Maui.Platforms.MacOS.Platform;

namespace AppKitHost;

internal static class MacLibraryToolbar
{
	public static void Configure(Page page, Action<string> searchLibrary)
	{
		var search = new MacOSSearchToolbarItem
		{
			Placeholder = "Search library",
			PreferredWidth = 240,
		};
		search.TextChanged += (_, args) => searchLibrary(args.NewTextValue);
		MacOSToolbar.SetSearchItem(page, search);
		MacOSToolbar.SetSidebarLayout(page, [MacOSToolbarLayoutItem.ToggleSidebar]);
		MacOSToolbar.SetContentLayout(page,
		[
			MacOSToolbarLayoutItem.Title,
			MacOSToolbarLayoutItem.FlexibleSpace,
			MacOSToolbarLayoutItem.Search(search),
		]);
	}
}
