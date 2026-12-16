using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Services.BroadCastNotification
{
    public record BroadCastNotificationResult(
        bool SignalRSent,
        int EmailRecipientCount,
        bool EmailSent,
        string? EmailError = null);

    public interface IBroadCastNotificationService
    {
        Task<BroadCastNotificationResult> NotifyBroadCastAsync(
            BroadCast broadCast,
            CancellationToken cancellationToken = default);
    }
}
