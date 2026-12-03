using System.Security.Claims;

namespace Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Transform;

/// <summary>
///     Reads the fleet of the authenticated user from the JWT "fleetId" claim issued by IAM.
/// </summary>
public static class FleetClaims
{
    /// <returns>The fleet id, or null for administrators, users without fleet or anonymous calls.</returns>
    public static int? GetFleetId(this ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true) return null;
        if (user.IsInRole("admin")) return null;
        return int.TryParse(user.FindFirstValue("fleetId"), out var fleetId) ? fleetId : null;
    }
}
