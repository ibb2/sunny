# Library Browser

From the root of `seeitsnative`:

```sh
dotnet run --project prototypes/AppKitHost/AppKitHost.csproj
```

## Search and selection

- In **All books**, click **Search library** and type `tre`. Press Left, Backspace, then type `r`. The text goes from `tre` to `te` and back to `tre` as the count goes from one book to four and back to one. This checks both focus and caret position.
- Clear search, select **Braiding Sweetgrass**, and click the title sort button. The checkmark and selection footer should follow the same book as it moves from second to eighth.

## Sidebar and title bar

Click the sidebar icon in the title bar twice. The native outline disappears and returns, and the title and content move with it. On the tested Mac, the expanded sidebar reaches the window edges and shares its top area with the window controls. The preview does not show a visibly detached panel with a gap around it.

MAUI Labs creates the window, split view controller, outline, and search field. The prototype enables collapse on the existing AppKit sidebar item. The list is a MAUI CollectionView and draws a checkmark from the selected book ID because the Labs handler does not redraw the native highlight when selection is restored programmatically after a sort.

## Verified environment

- macOS 27.2.1 on Arm64, Xcode 27.2
- .NET SDK 11.0.101, workload set 11.0.101.1
- `macos` manifest 27.2.11078 and `maui` manifest 11.0.0
- `Microsoft.Maui.Controls` 11.0.10
- `Microsoft.Maui.Platforms.MacOS` and `Microsoft.Maui.Platforms.MacOS.Essentials` 0.1.0-preview.16.26607.2
