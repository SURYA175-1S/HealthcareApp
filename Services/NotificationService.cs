
using System;

namespace PerfintHealthcareApp.Services
{
    // Delegate declaration
    public delegate void OperationNotificationHandler(string message);

    public static class NotificationService
    {
        // Event declaration
        public static event OperationNotificationHandler? OperationCompleted;

        // Method to raise the event
        public static void Notify(string message)
        {
            OperationCompleted?.Invoke(message);
        }
    }
}
