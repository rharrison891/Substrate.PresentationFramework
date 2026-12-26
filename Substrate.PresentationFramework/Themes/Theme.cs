using Substrate.PresentationFramework.Icons;
using System.Windows;

namespace Substrate.PresentationFramework.Themes;

/// <summary>
/// Describes a theme and the resource dictionary that supplies its styles.
/// </summary>
public sealed class Theme
{
    #region Built-in Themes

    /// <summary>Gets the built-in Default theme.</summary>
    public static Theme Default { get; } = CreateBuiltIn("Default");

    /// <summary>Gets the built-in Light theme.</summary>
    public static Theme Light { get; } = CreateBuiltIn("Light");

    /// <summary>Gets the built-in Dark theme.</summary>
    public static Theme Dark { get; } = CreateBuiltIn("Dark");

    /// <summary>Gets the built-in Spring theme.</summary>
    public static Theme Spring { get; } = CreateBuiltIn("Spring");

    /// <summary>Gets the built-in Summer theme.</summary>
    public static Theme Summer { get; } = CreateBuiltIn("Summer");

    /// <summary>Gets the built-in Autumn theme.</summary>
    public static Theme Autumn { get; } = CreateBuiltIn("Autumn");

    /// <summary>Gets the built-in Winter theme.</summary>
    public static Theme Winter { get; } = CreateBuiltIn("Winter");

    #endregion

    #region Properties

    /// <summary>Gets the theme identifier.</summary>
    public string Name { get; }

    /// <summary>Gets the location of the theme resources.</summary>
    public Uri ResourceDictionaryUri { get; }

    /// <summary>Gets the name displayed in the theme selector.</summary>
    public string DisplayName { get; private set; }

    /// <summary>Gets the description supplied by the theme.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the author specified in the theme metadata.</summary>
    public string? Author { get; private set; }

    /// <summary>Gets the icon used in the theme selector.</summary>
    public IconDescriptor? Icon { get; private set; }

    #endregion

    /// <summary>Identifies a theme by name and resource dictionary location.</summary>
    public Theme(string name, Uri resourceDictionaryUri)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(resourceDictionaryUri);

        Name = name;
        DisplayName = name;
        ResourceDictionaryUri = resourceDictionaryUri;
    }

    #region Methods

    private static Theme CreateBuiltIn(string name)
    {
        return new Theme(
            name,
            new Uri(
                $"pack://application:,,,/Substrate.PresentationFramework;component/Themes/Palettes/{name}.xaml",
                UriKind.Absolute));
    }

    internal bool IsMetadataLoaded { get; private set; }

    internal void LoadMetadata()
    {
        if (IsMetadataLoaded)
            return;

        var dictionary = new ResourceDictionary
        {
            Source = ResourceDictionaryUri
        };

        LoadMetadata(dictionary);
    }

    internal void LoadMetadata(ResourceDictionary dictionary)
    {
        if (IsMetadataLoaded)
            return;

        DisplayName = dictionary["Theme.DisplayName"] as string ?? Name;
        Description = dictionary["Theme.Description"] as string;
        Author = dictionary["Theme.Author"] as string;
        Icon = dictionary["Theme.Icon"] as IconDescriptor;

        IsMetadataLoaded = true;
    }

    /// <summary>Returns the display name.</summary>
    public override string ToString() => DisplayName;

    #endregion
}
