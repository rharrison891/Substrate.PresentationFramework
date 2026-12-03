using Substrate.Core.Services;
using System.Reflection;

namespace Substrate.Core;

public static class NavigationExtensions
{
    private static readonly MethodInfo NavigateMethod =
        typeof(INavigationService)
            .GetMethods()
            .Single(m => m.Name == nameof(INavigationService.NavigateToAsync)
                      && m.IsGenericMethodDefinition);

    public static Task<bool> NavigateToAsync(
        this INavigationService navigation,
        Type viewModelType,
        object? parameter = null)
    {
        if (!typeof(SubstrateViewModel).IsAssignableFrom(viewModelType))
            throw new ArgumentException(
                "Type must derive from SubstrateViewModel.",
                nameof(viewModelType));

        var method = NavigateMethod.MakeGenericMethod(viewModelType);

        return (Task<bool>)method.Invoke(navigation, [parameter])!;
    }
}