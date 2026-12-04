using System.Security.Claims;

namespace Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Transform;

/// <summary>
///     Reads the identity of the authenticated user from the JWT issued by IAM.
/// </summary>
public static class IncidentClaims
{
    /// <returns>
    ///     Null for administrators (no restriction); otherwise the fleet of the user, or 0 (no access) without fleet.
    /// </returns>
    public static int? GetIncidentFleetScope(this ClaimsPrincipal user)
    {
        if (user.IsInRole("admin")) return null;
        return int.TryParse(user.FindFirstValue("fleetId"), out var fleetId) ? fleetId : 0;
    }

    public static int GetIncidentUserId(this ClaimsPrincipal user)
    {
        return int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ? userId : 0;
    }
}