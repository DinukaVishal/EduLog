using EduLog.Core.Entities;
using System;
using System.Collections.Generic;

namespace EduLog.Infrastructure.Observers
{
    /// <summary>
    /// Event arguments for attendance changes
    /// </summary>
    public class AttendanceChangedEventArgs : EventArgs
{
        public int StudentId { get; set; }
        public int AttendanceId { get; set; }
    public AttendanceStatus Status { get; set; }
        public DateTime Date { get; set; }
     public string? Notes { get; set; }
  public ChangeType ChangeType { get; set; }
    }

    public enum ChangeType
 {
  Added,
        Updated,
    Deleted
    }

    /// <summary>
    /// Observer Interface for attendance changes
    /// </summary>
    public interface IAttendanceObserver
    {
        void OnAttendanceChanged(AttendanceChangedEventArgs args);
        string ObserverName { get; }
    }

    /// <summary>
    /// Subject for attendance management - Observer Pattern
    /// Notifies all registered observers when attendance changes
    /// </summary>
    public class AttendanceSubject
    {
private readonly List<IAttendanceObserver> _observers = new();
  private static readonly Lazy<AttendanceSubject> _instance =
  new Lazy<AttendanceSubject>(() => new AttendanceSubject());

        private AttendanceSubject() { }

        /// <summary>
  /// Singleton instance of AttendanceSubject
        /// </summary>
        public static AttendanceSubject Instance => _instance.Value;

        /// <summary>
        /// Attach an observer to receive notifications
  /// </summary>
        public void Attach(IAttendanceObserver observer)
        {
      if (!_observers.Contains(observer))
   {
    _observers.Add(observer);
       Console.WriteLine($"[AttendanceSubject] Observer '{observer.ObserverName}' attached. Total observers: {_observers.Count}");
      }
        }

        /// <summary>
        /// Detach an observer from receiving notifications
        /// </summary>
        public void Detach(IAttendanceObserver observer)
   {
    if (_observers.Remove(observer))
  {
      Console.WriteLine($"[AttendanceSubject] Observer '{observer.ObserverName}' detached. Total observers: {_observers.Count}");
            }
        }

        /// <summary>
   /// Notify all observers about attendance change
   /// </summary>
  public void Notify(AttendanceChangedEventArgs args)
        {
   Console.WriteLine($"[AttendanceSubject] Notifying {_observers.Count} observers about attendance change (Student ID: {args.StudentId}, Status: {args.Status})");
            
            foreach (var observer in _observers)
    {
    try
   {
       observer.OnAttendanceChanged(args);
  }
catch (Exception ex)
  {
      Console.WriteLine($"[AttendanceSubject] Error notifying observer '{observer.ObserverName}': {ex.Message}");
      }
    }
        }

        /// <summary>
        /// Get count of attached observers
        /// </summary>
   public int ObserverCount => _observers.Count;
    }

    /// <summary>
    /// Dashboard Observer - Updates dashboard statistics
    /// </summary>
    public class DashboardObserver : IAttendanceObserver
 {
        public string ObserverName => "DashboardObserver";

   public void OnAttendanceChanged(AttendanceChangedEventArgs args)
        {
            Console.WriteLine($"[{ObserverName}] Refreshing dashboard statistics for Student ID: {args.StudentId}");
     
        // Trigger dashboard refresh
   // In MVVM, this would call ViewModel.RefreshStatistics()
  DashboardRefreshRequested?.Invoke(this, args);
 }

        public event EventHandler<AttendanceChangedEventArgs>? DashboardRefreshRequested;
    }

    /// <summary>
    /// Notification Observer - Sends notifications
    /// </summary>
    public class NotificationObserver : IAttendanceObserver
 {
        public string ObserverName => "NotificationObserver";

        public void OnAttendanceChanged(AttendanceChangedEventArgs args)
  {
            Console.WriteLine($"[{ObserverName}] Sending notification for Student ID: {args.StudentId}, Status: {args.Status}");
  
   // Send notification (email, SMS, push notification, etc.)
       // Implementation depends on notification service
  NotificationSent?.Invoke(this, args);
   }

        public event EventHandler<AttendanceChangedEventArgs>? NotificationSent;
    }

    /// <summary>
    /// Analytics Observer - Updates analytics data
    /// </summary>
    public class AnalyticsObserver : IAttendanceObserver
    {
   public string ObserverName => "AnalyticsObserver";

        public void OnAttendanceChanged(AttendanceChangedEventArgs args)
   {
            Console.WriteLine($"[{ObserverName}] Updating analytics for Student ID: {args.StudentId}");
      
        // Update analytics/statistics
// Calculate attendance rate, trends, etc.
      AnalyticsUpdated?.Invoke(this, args);
 }

        public event EventHandler<AttendanceChangedEventArgs>? AnalyticsUpdated;
    }
}
