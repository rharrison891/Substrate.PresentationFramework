# Framework review and control template coverage

This is the earlier alpha review. See [preview verification](PREVIEW-REVIEW.md)
for current template, DI, command, contrast and packaging findings.

This review starts from the published `0.1.0-alpha.3` baseline at
`51ee934`. Its scope includes the production packages, generation tooling,
verification executables, sample application, and release workflows. The
feature branch builds on the existing property, command and WPF infrastructure.

## Changes in this branch

- Added theme-aware templates for TextBox, RichTextBox, RepeatButton,
  ToggleButton, TabControl, TabItem, TreeView and TreeViewItem. The standalone
  ComboBoxItem now uses the themed container style.
- Completed the shared button styles and updated ComboBox, ListBox, their
  item styles, CheckBox, RadioButton, Expander and IconButton. Window chrome
  uses semantic hover colors and names its icon controls for automation.
- Preserved native editor hosts, editable combo and popup parts, the selected
  tab content host, and hierarchical item presenters. The tab, list and
  tree tests exercise native container generation, template selection,
  scrolling or virtualisation.
- Removed the ListBox's reference to the undefined `Substrate.Padding` key
  and replaced its fixed blue selection colors. All seven palettes now
  supply a `Substrate.Brush.PressedForeground` for contrast with their
  pressed fill.
- Detached window overlays on close. Template replacement still moves
  a window's overlays to its new presenter. The sample and package consumer
  opt into the console in Debug and omit its reference in Release.
- Centralised external package versions, added an isolated package consumer,
  and put build, dependency and artifact verification behind a shared release
  script. See the [release guide](RELEASE.md).

ComboBox, TabControl and TreeView now create the corresponding Substrate
item containers for data items. They still accept user-supplied WPF item
containers and preserve native `ItemContainerStyle` and
`ItemContainerStyleSelector` precedence. ListBox already created Substrate
items. Its generated items now acquire their chrome from the type's theme
style, which allows a caller-supplied style selector to run. Existing keyed
ListBoxItem and ComboBoxItem styles remain available for explicit styles
targeting native containers.

## Architecture and lifecycle

| Area | Implementation and extension points |
| --- | --- |
| Core properties | `SubstrateObject` stores typed values per instance and publishes `INotifyPropertyChanged`. `ObservableProperty` stores defaults and callbacks by owner and name. An unregistered wrapper uses the same storage with the CLR default. |
| WPF properties | `Property` registers native WPF metadata and indexes its identifiers. Generated accessors delegate to WPF for local, inherited, styled, bound and animated values. A private key enables owner-only updates to a read-only dependency property. |
| Callback discovery | `CallbackResolver` validates exact declared signatures and compiles delegates at registration. Core supports a pre-storage callback. WPF uses native validation, coercion and effective change callbacks. See the [property guide](PROPERTY-INFRASTRUCTURE.md) for call order and emission examples. |
| Commands | Typed synchronous and asynchronous `ICommand` implementations check parameter compatibility. Async commands expose state, cancellation and an awaitable path. Separate generated event command properties subscribe to native events only while a command is assigned. |
| Generation | Roslyn discovers suitable public WPF controls from reference packs, applies `generation.json`, then validates handwritten collisions and callback signatures. The CLI provides discovery, preview and staged validation. `OutputWriter` owns two files under `Generated` and checks their ownership markers before replacing them. Subclasses keep native inheritance and extend through partials and theme styles. |
| Navigation and DI | Observable Core navigation tracks current entry and bounded back and forward history. Lifecycle callbacks can veto or initialise, and history commits after presentation succeeds. Each host attaches on load and detaches on unload. The DI factory uses `ActivatorUtilities.CreateInstance` to create view models with constructor injection. Applications can register their own factory and navigation lifetimes before `AddSubstrate()`. |
| Animation | `AnimationRunner` dispatches to the owning UI thread, tracks the active clock per target and property, and supersedes or cancels prior operations. Final values use `SetCurrentValue`. `AnimationSettings` observes WPF client-area animation preferences, and `SubstrateNavigationHost` cancels transitions when replaced or unloaded. |
| Themes | `ThemeManager` registers palettes, caches theme metadata and swaps its own merged dictionary in place on the application dispatcher. Existing controls resolve changes through dynamic resources. The title bar subscribes only while loaded. |
| Icons | Providers pair strongly typed enum values with a `FontFamily` in an `IconDescriptor`. The Material and MDL2 markup extensions create those descriptors in XAML. `IconBlock` binds the descriptor's glyph and font to a text element. |
| Overlays | Core exposes overlay contracts and the registry, which retains its historical `Substrate.PresentationFramework.Overlays` namespace. The WPF presenter registers visual children and handles Z-order. The window owns an overlay collection and a service unless DI supplies one. Register a separate scope for every window. |
| DeveloperTools | A separate WPF assembly registers a console and providers through optional DI extensions. It filters and orders entries, lazily creates tool views and keeps each view for the lifetime of its console entry. |
| Handwritten controls | ModernTextBox builds on the native editor with routed editing actions, binding-preserving changes and an optional committed buffer. Clock ties its dispatcher timer to load and unload. LabelledContent uses independent label and content presenters. Window, title bar, dockable control and overlay presenter handle chrome, drag parts and overlays. |

## Coverage for all 59 generated controls

Names in the table omit the common `Substrate` prefix. WPF provides the
native template parts and internal container behavior for the fallback
groups. The assembly includes a style resource entry for every generated
type, including the bare `Control` extension point.

| Coverage | Controls |
| --- | --- |
| Handwritten templates (19) | Button, CheckBox, ComboBox, ComboBoxItem, Expander, ListBox, ListBoxItem, RadioButton, RepeatButton, RichTextBox, ScrollBar, TabControl, TabItem, TextBox, ToggleButton, ToolTip, TreeView, TreeViewItem, Window |
| Theme setters with WPF templates (11) | ContextMenu, GroupBox, ListView, ListViewItem, Menu, MenuItem, ProgressBar, Separator, Slider, StatusBar, StatusBarItem |
| DataGrid and internal containers (7) | DataGrid, DataGridCell, DataGridRow, DataGridCellsPresenter, DataGridColumnHeader, DataGridColumnHeadersPresenter, DataGridRowHeader |
| Calendar and document or navigation controls (8) | Calendar, DatePicker, DocumentViewer, FlowDocumentPageViewer, FlowDocumentReader, FlowDocumentScrollViewer, Frame, NavigationWindow |
| Native fallback for chrome, containers and base types (14) | ContentControl, Control, GridSplitter, GridViewColumnHeader, GroupItem, HeaderedContentControl, HeaderedItemsControl, ItemsControl, Label, ResizeGrip, ScrollViewer, Thumb, ToolBar, UserControl |

The DataGrid, Calendar, document viewers and toolbar have substantial
template-specific behavior. For example, DataGrid's presenters participate in
virtualisation, editing, resizing and scroll synchronisation. These groups
continue using their WPF templates. Future replacements should start with
tests for those concrete contracts and per-control prototypes.
[WPF control styles and named template parts](https://learn.microsoft.com/en-us/dotnet/framework/wpf/controls/control-styles-and-templates).

## Package and resource findings

`ThemeInfo` locates `Themes/Generic.xaml` in PresentationFramework. It merges
the icon font resources, the Dark fallback palette, generated native-based
styles, handwritten control dictionaries and finally handwritten style
overrides. Later entries win for the same key. Application-level palettes
take precedence when `ThemeManager` applies one. Calling `Initialize()`
selects the named Default palette, which is distinct from the Dark fallback.
Framework dictionaries use CLR namespaces. The assembly maps the public
XAML URI for external consumers.

An isolated Release WPF app restored the four alpha.3 archives previously
downloaded from NuGet.org. The observed ModernTextBox had its native
`PART_ContentHost`, loaded its automatic style with an empty application
resource dictionary, cleared a two-way binding, received the next source
update, and changed colors through all seven palettes. The packaged
Material font supplied the actual Search glyph and all three font streams
resolved. A separate run using the existing local alpha.3 artifacts also
passed these checks. The originally reported discrepancy was not reproduced
in the standalone app. Diagnosing it in the affected consumer would require
its resolved package version, runtime assembly path and application style
declarations.

The candidate package test restores exact versions through package source
mapping and a fresh global-packages directory. This avoids silently using a
previously cached archive with the same ID and version. The Debug app
loads the DeveloperTools assembly and console template through an explicit
reference. The Release app resolves the overlay infrastructure without the
DeveloperTools dependency. The console shortcut defaults off in a Release
framework build, so a Debug app using the package enables it explicitly.

The first candidate run exposed a 270-character dependency DLL path from
staging the consumer and its cache below the checkout. NuGet had extracted
the file, but the Windows build's assembly resolver treated the path as
missing. The consumer now runs in a short temporary directory.

## Recommendations before Kitten integration

| Priority | Finding | Follow-up |
| --- | --- | --- |
| High | Core callback exceptions after storage can prevent notification. The dictionaries and command execution gate assume single-threaded access. | Emit thin wrappers and typed delegates through the existing contracts. Agree on how generated consumers handle callback exceptions and re-entrancy before adding automatic retry, computed dependencies or cross-thread writes. |
| High | Native WPF writes can bypass CLR setters. The resolution registries intentionally cover properties registered through their respective helpers. | Emit registered identifiers for WPF state, use native IDs for native properties, keep read-only keys private and choose `SetCurrentValue` for binding-preserving internal changes. Exercise generated examples against both source and NuGet. |
| High | Default DI navigation is singleton and a navigation service allows one attached presenter. Its default factory resolves from the root provider. | Register scoped navigation and its factory explicitly for applications with multiple windows. Keep a separate navigation service per concurrent host. A lifetime default change needs a compatibility decision. |
| High | Deferred ModernTextBox editing may write `NumericValue` before `CommittedText` validation fails when both are bound. WPF binding errors cannot guarantee an atomic commit across both sources. | Prefer one authoritative committed model binding for new code. Define validation and commit semantics before changing existing behavior. Cover culture, input methods and read-only/deferred transitions. |
| Medium | Overlay service registration follows the template's visual children. A queued overlay is unavailable through the service until its visual attaches. Template replacement produces remove/add notifications. `VisibilityChanged` follows effective WPF visibility while `IOverlayable.IsVisible` reads the overlay's own `Visibility`. | Specify a logical registration lifecycle and visibility event contract before separating model ownership from the presenter. Exercise template replacement, parent hiding, re-entrant handlers and scope disposal. |
| Medium | Navigation restores the previous entry and visual if presentation fails, while lifecycle callbacks may already have performed side effects. A property subscriber can also throw during initial navigation-state notification. | Define partial failures and cancellation explicitly. Add tests for faults at each lifecycle boundary, including host detach during a transition. |
| Medium | Animation cancellation and clock cleanup depend on dispatcher progress. Theme operations synchronously marshal cross-thread calls to the application dispatcher. | Add stress coverage for superseding animations, shutdown with pending work, and cross-thread requests. Document UI-thread ownership for framework services and resource changes. |
| Medium | Runtime registration pins type keys in static registries, and convention callbacks compile expression trees. The generator picks the latest installed .NET 10 reference packs unless explicitly supplied. | Use explicit delegates where Kitten knows its callbacks. Plan separate experiments for collectible contexts or AOT if needed, and pin reference packs for repeatable checks when SDK metadata changes. |
| Medium | Complex native templates and custom chrome still need broader accessibility and rendering coverage. | Verify keyboard traversal with real input, right-to-left layout, touch scrolling, high contrast and Narrator before replacing more WPF templates. |
| Low | Developer tool views are kept for the console lifetime. The convenience `DeveloperToolProvider` class is in the global namespace. | Define disposal semantics for tools holding resources and keep existing type identity when introducing a namespaced convenience API. |

## Verification

- The starting checkpoint passed 17 portable tests, 11 WPF tests and
  generation validation for 59 controls.
- The branch passed 20 portable and generation tests plus 20 Windows WPF
  tests. All 59 generated styles resolved through `Generic.xaml`. Staged
  generation validation passed and the checked-in generated files matched.
- The local dry run built four Release packages, checked package identity,
  dependency versions and hashes, and passed standalone Debug and Release
  consumer checks.
- The release guards rejected an out-of-sync ref, a missing ref, a dirty
  checkout, package provenance from another commit, and an unexpected
  package version. The NuGet.org version check rejected the existing
  PresentationFramework alpha.3. The publishing job and environment
  approval require a future authorised GitHub run.
