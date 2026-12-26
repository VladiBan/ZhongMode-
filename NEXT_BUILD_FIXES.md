# Next Build: Theme and Reported Bug Investigation

## Added
- Dark Liquid Glass remains the default.
- Settings now includes Dark Liquid Glass and Light Liquid Glass.
- Theme selection is saved under `%AppData%\ZhongMode\theme.txt`.
- XAML colors now use runtime palette resources so the appearance can switch without recreating pages.

## Dictionary bug investigation
- Inspected `LookupWord()`, `CedictDictionary.Search()`, the result controls, and the CC-CEDICT file path.
- Confirmed the bundled dictionary exists (about 9.8 MB) and the parser pattern reads 125,674 entries from it.
- Tested representative searches against the source data: `你好` returns the `ni3 hao3 / hello; hi` entry; `hello` and `ni hao` also return matches.
- The C# lookup path assigns the first result to the result TextBlocks and alternatives to the ItemsControl. No clear search/data failure was found.
- Removed the custom TextBox ControlTemplate and returned to WPF's built-in editing template. A custom template can make text editing or display fail if its content host differs from WPF's expected template contract. This is a plausible UI cause, not a confirmed reproduction.
- Dictionary page now focuses the input when opened and keeps a visible match count after successful searches.

## Shortcut dropdown bug investigation
- `SelectedValuePath="Tag"`, item tags, and enum names match; the event logic does not show a mismatch.
- Added an explicit item style and `TextElement.Foreground` to control both popup rows and the closed selected-text display. This targets the likely native ComboBox template/system-color issue behind white-on-white text.

## Test status
- XML/XAML syntax validation passed.
- Dictionary file and parser/search examples were checked outside WPF.
- No Windows WPF build or live UI test was available here. Test in Visual Studio on Windows: switch both themes, type and search `你好`, `hello`, and `ni hao`, then open/change the shortcut dropdown and confirm the selected text and popup stay readable.
