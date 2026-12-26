using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Controls;

namespace Substrate.TestApplication;

/// <remarks>Demonstrates window-scoped developer tools.</remarks>
public partial class DevConsoleTestWindow : SubstrateWindow
{
    /// <summary>Initializes the developer console sample window.</summary>
    public DevConsoleTestWindow()
    {
        InitializeComponent();
    }

    /// <summary>Initializes the sample with registered overlays and optional developer tools.</summary>
    public DevConsoleTestWindow(
        IOverlayService overlayService,
        IEnumerable<IOverlayable> overlays,
        IDeveloperConsole? developerConsole = null)
        : base(overlayService, overlays, developerConsole)
    {
#if DEBUG
        SetCurrentValue(CanShowDevConsoleProperty, developerConsole is not null);
#endif
        InitializeComponent();
    }
}
