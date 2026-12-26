using Microsoft.Extensions.Logging;
using System;

namespace Substrate.Logging;

/// <summary>Provides application-wide access to the configured logger factory.</summary>
public static class SubstrateLogging
{
    private static ILoggerFactory? _factory;

    /// <summary>Sets the factory used for subsequent logger requests.</summary>
    public static void Initialize(ILoggerFactory factory)
    {
        _factory = factory;
    }

    /// <summary>Creates a logger for the type, or returns null if no factory is configured.</summary>
    public static ILogger? GetLogger<T>()
    {
        return _factory?.CreateLogger<T>();
    }

    /// <summary>Creates a logger using the type name, or returns null if no factory is configured.</summary>
    public static ILogger? GetLogger(Type type)
    {
        return _factory?.CreateLogger(type.FullName ?? type.Name);
    }

    /// <summary>Forgets the current factory without disposing it.</summary>
    public static void Reset()
    {
        _factory = null;
    }
}
