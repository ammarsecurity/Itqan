using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace AlNoor.Api.Services;

public static class ControllerExtensions
{
    public static int GetUserId(this ControllerBase c)
    {
        var id = c.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(id, out var v) ? v : 0;
    }

    public static string? GetRole(this ControllerBase c) =>
        c.User.FindFirstValue(ClaimTypes.Role);
}
