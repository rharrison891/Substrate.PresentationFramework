using Substrate.PresentationFramework.Icons;
using System.Windows;

namespace Substrate.PresentationFramework.Themes;

/// <summary>
/// Represents a resource dictionary containing a theme definition.
/// </summary>
public sealed class Theme
{
    #region Built-in Themes

    public static Theme Default { get; } = CreateBuiltIn("Default");

    public static Theme Light { get; } = CreateBuiltIn("Light");

    public static Theme Dark { get; } = CreateBuiltIn("Dark");

    public static Theme Spring { get; } = CreateBuiltIn("Spring");

    public static Theme Summer { get; } = CreateBuiltIn("Summer");

    public static Theme Autumn { get; } = CreateBuiltIn("Autumn");

    public static Theme Winter { get; } = CreateBuiltIn("Winter");

    #endregion

    #region Properties

    public string Name { get; }

    public Uri ResourceDictionaryUri { get; }

    public string DisplayName { get; private set; }
    public string? Description { get; private set; }
    public string? Author { get; private set; }
    public IconDescriptor? Icon { get; private set; }


    #endregion

    #region Constructor

    public Theme(string name, Uri resourceDictionaryUri)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(resourceDictionaryUri);

        Name = name;
        DisplayName = name;
        ResourceDictionaryUri = resourceDictionaryUri;
    }

    #endregion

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
    public override string ToString() => DisplayName;

    #endregion
}
