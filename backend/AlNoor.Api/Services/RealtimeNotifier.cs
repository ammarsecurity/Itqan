using AlNoor.Api.Data;
using AlNoor.Api.Dtos;
using AlNoor.Api.Hubs;
using AlNoor.Api.Models;
using AlNoor.Api.Services;
using Microsoft.AspNetCore.SignalR;

namespace AlNoor.Api.Services;

/// <summary>إرسال الأحداث اللحظية عبر SignalR + حفظ الإشعارات في قاعدة البيانات.</summary>
public class RealtimeNotifier
{
    private readonly IHubContext<RealtimeHub> _hub;
    private readonly AppDbContext _db;

    public RealtimeNotifier(IHubContext<RealtimeHub> hub, AppDbContext db)
    {
        _hub = hub;
        _db = db;
    }

    /// <summary>إرسال إشعار لطالب وحفظه</summary>
    public async Task NotifyStudentAsync(int studentId, string title, string body, NotificationType type)
    {
        var n = new Notification { StudentId = studentId, Title = title, Body = body, Type = type };
        _db.Notifications.Add(n);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group(RealtimeHub.StudentGroup(studentId))
            .SendAsync("ReceiveNotification", n.ToDto());
    }

    /// <summary>تحديث حالة الاشتراك لحظياً لدى الطالب</summary>
    public Task SubscriptionUpdatedAsync(int studentId, SubscriptionStatusDto status) =>
        _hub.Clients.Group(RealtimeHub.StudentGroup(studentId))
            .SendAsync("SubscriptionUpdated", status);

    /// <summary>بثّ رسالة دردشة للطرف الآخر (الطالب + الإدارة)</summary>
    public async Task BroadcastMessageAsync(ChatMessage msg)
    {
        var dto = msg.ToDto();
        await _hub.Clients.Group(RealtimeHub.StudentGroup(msg.StudentId)).SendAsync("ReceiveMessage", dto);
        await _hub.Clients.Group(RealtimeHub.AdminsGroup).SendAsync("ReceiveMessage", dto);
    }

    /// <summary>إعلام الإدارة بحدث جديد (مثل وصل دفع جديد)</summary>
    public Task NotifyAdminsAsync(string @event, object payload) =>
        _hub.Clients.Group(RealtimeHub.AdminsGroup).SendAsync(@event, payload);
}
