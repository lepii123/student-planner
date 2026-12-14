using System.Globalization;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Configuration;

/// <summary>
/// Ograničenje rute za React fallback (D62): putanja pripada Reactu, osim ako počinje s
/// <c>api</c> ili <c>uploads</c> (bez obzira na velika/mala slova). Tako nepostojeća API ruta
/// i dalje vraća JSON (neprijavljeni 401, prijavljeni 404), a postojeća ruta s krivom metodom 405,
/// umjesto da dobije index.html.
/// </summary>
public sealed class SpaRouteConstraint : IRouteConstraint
{
    private static readonly string[] ServerSegments = ["api", AnnouncementImageStorage.UrlPath.TrimStart('/')];

    public bool Match(
        HttpContext? httpContext,
        IRouter? route,
        string routeKey,
        RouteValueDictionary values,
        RouteDirection routeDirection)
    {
        // "/" nema vrijednosti parametra: početna stranica pripada Reactu.
        if (!values.TryGetValue(routeKey, out var value) || value is null)
        {
            return true;
        }

        var path = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        var firstSegment = path.Split('/', 2)[0];
        return !ServerSegments.Contains(firstSegment, StringComparer.OrdinalIgnoreCase);
    }
}
