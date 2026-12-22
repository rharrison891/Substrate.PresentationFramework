using Microsoft.Extensions.Logging;
using System;

namespace Substrate.Logging;

public static class SubstrateLogging
{
    private static ILoggerFactory? _factory;

    public static void Initialize(ILoggerFactory factory)
    {
        _factory = factory;
    }

    public static ILogger? GetLogger<T>()
    {
        return _factory?.CreateLogger<T>();
    }

    public static ILogger? GetLogger(Type type)
    {
        return _factory?.CreateLogger(type.FullName ?? type.Name);
    }

    public static void Reset()
    {
        _factory = null;
    }
}