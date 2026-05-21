using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AlNoor.Api.Hubs;

/// <summary>
/// قناة الزمن الحقيقي: إشعارات التفعيل/المحتوى، تحديث حالة الاشتراك، والدردشة المباشرة.
/// كل طالب ينضم لمجموعة باسمه، والإدارة تنضم لمجموعة "admins".
/// </summary>
[Authorize]
public class RealtimeHub : Hub
{
    public static string StudentGroup(int studentId) => $"student-{studentId}";
    public const string AdminsGroup = "admins";

    public override async Task OnConnectedAsync()
    {
        var role = Context.User?.FindFirstValue(ClaimTypes.Role);
        var id = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (role == "Admin")
            await Groups.AddToGroupAsync(Context.ConnectionId, AdminsGroup);
        else if (role == "Student" && id is not null)
            await Groups.AddToGroupAsync(Context.ConnectionId, StudentGroup(int.Parse(id)));

        await base.OnConnectedAsync();
    }

    /// <summary>الإدارة تنضم لغرفة محادثة طالب محدد لمتابعتها لحظياً</summary>
    public Task JoinStudentRoom(int studentId) =>
        Groups.AddToGroupAsync(Context.ConnectionId, StudentGroup(studentId));

    public Task LeaveStudentRoom(int studentId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, StudentGroup(studentId));
}
