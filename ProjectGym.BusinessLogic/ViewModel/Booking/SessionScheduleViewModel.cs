using System.ComponentModel.DataAnnotations;

namespace ProjectGym.BusinessLogic.ViewModel.Booking;

public sealed class SessionScheduleViewModel
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int Capacity { get; set; }
    public int BookedCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string DateDisplay => StartTime.ToString("MMM dd, yyyy");
    public string TimeRangeDisplay => $"{StartTime:hh:mm tt} - {EndTime:hh:mm tt}";
    public string Duration => $"{(int)(EndTime - StartTime).TotalHours} Hours {(EndTime - StartTime).Minutes} Minutes";
    public int AvailableSlots => Math.Max(0, Capacity - BookedCount);
}

public sealed class CreateBookingViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Invalid session.")]
    public int SessionId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Select a member.")]
    public int MemberId { get; set; }
}

public sealed class MemberForSessionViewModel
{
    public int MemberId { get; set; }
    public int SessionId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public DateOnly BookingDate { get; set; }
    public bool IsAttended { get; set; }
}
