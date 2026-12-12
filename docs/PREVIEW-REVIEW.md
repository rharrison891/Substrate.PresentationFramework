# Public preview verification

## Starting point

Clean master at fa5ebd0 (origin/master), SDK 10.0.401, Windows, four projects
at 0.1.0-alpha.4. The ignored Packages folder held older alpha.1 archives.
Debug and Release builds each produced zero warnings and zero errors. Debug
verification took 61.68 s including restore, 14.38 s for the solution build,
20/20 portable tests, staged generation and 20/20 non-interactive STA tests.
The additional desktop run passed 23/23 including those 20. The incremental
Release build took 6.38 s. Times describe this checkout and warm caches.

## Milestone 1

The previous style-key check could pass even when controls rendered empty.
Instantiating all 59 generated types in an STA, comparing to initialized WPF
bases and applying templates exposed two problems.

* Eleven types (GroupBox, ListView and item, menu, menu item, context menu,
  slider, separator, progress bar, status bar and item) lost native templates
  in setter-only theme styles. Their styles now inherit WPF templates,
  including the ListBox and ListBoxItem defaults for plain list views.
* Three flow document controls and HeaderedItemsControl threw during theme
  lookup. The generator now keeps their inherited style key and omits the
  unresolved type-key reference. The partial initialization hook remains.
  The generated hover text default also no longer duplicates the hover fill.

The suite compares named parts when present on the native default template.
Composite template checks cover corner radii on labelled content, navigation,
clock, dock, tooltip and window chrome, check/radio border thickness and
window and dock content formatting. Chrome now observes later assignments.
The catalogue is unchanged. Roslyn found 561 DependencyObject types and 59
eligible public controls. Abstract, sealed, generic, non-control and
inaccessible-constructor types stay out. Six event names are opted in,
with 6,592 event exclusions. Regeneration writes only the two owned files,
and freshness, duplicate handling, deterministic output, manual hooks and
staged compilation are checked. Native-template controls can expose generated
appearance properties that only have an effect in a consuming template.
Radio glyphs remain circular. This is not pixel or exhaustive input coverage.

### CRM and Kitten interoperability

No control in the presentation library sets its own DataContext. All 59
generated controls passed a local-value check. Labelled content inherits
ContentControl.Content and its ContentPropertyAttribute. UI elements keep
logical inheritance, and a data template sees the presented item. The
label and chrome use template-relative bindings. The developer console is
a separate service-owned view with its own injected view model.

ContextTests compares a native tree with the Substrate equivalent for all
four customer layouts, explicit Content, ScrollViewer, ElementName, ancestor
and templated-parent lookup, a replaced root from DI, a local override,
selected customer changes, nested items, ContentPresenter and two-way edits.
Native WPF owns dependency property values. Tests cover inherited metadata,
validation and coercion, read-only keys, current values, styling, dynamic
resources, animations and cross-thread rejection. Keep mutable collections
on instances. Registration defaults are shared metadata.

The optional tests/KittenConsumer fixture needs Kitten.V 0.1.0-alpha.1.1.23
from the local feed. Run `dotnet run --project tests/KittenConsumer` after
installing the matching Substrate packages. It compiles direct references to
generated members at root, CustomerType and AddressType levels from native
and labelled XAML, then verifies changes after WPF processes queued bindings.
The alpha.4 fixture passed. An immediate read before dispatcher processing
was premature. Neither a Kitten defect nor a reason to change control
metadata was established. The exact earlier failing CRM source revision
is unavailable here. Current CRM uses Borders. No Kitten files were changed.
Milestone verification passed 20/20 portable tests in both configurations, 24/24 Debug STA and 27/27 Release STA including desktop tests, plus staged generation. Both builds had zero warnings and errors.
