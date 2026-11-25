namespace ProjectGym.BusinessLogic.ViewModel.Session
{

    public class SessionDetailsViewModel
    {
        public int Id { get; set; }
        public string Speciality { get; set; } = null!;
        public string CategoryName { get; set; } = null!;

        public string Description { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int MaxCapacity { get; set; }
        public int BookedCount { get; set; }
        public SessionStatus? Status { get; set; }

        public string Duration
        {
            get
            {
                var span = EndTime - StartTime;
                return $"{(int)span.TotalHours} Hours {span.Minutes} Minutes";
            }
        }
        public string HeaderClass
        {
            get
            {
                return Status switch
                {
                    SessionStatus.Upcoming => "session-header-upcoming",
                    SessionStatus.Ongoing => "session-header-ongoing",
                    SessionStatus.Completed => "session-header-completed",
                    _ => "session-header-completed"
                };
            }
        }
        public string Capacity => $"{BookedCount} / {MaxCapacity} slots";
        public string StartTimeRead
        {
            get
            {
                return StartTime.Day != EndTime.Day
                    ? $"{StartTime:dd/MM/yyyy} ({StartTime:hh:mm tt})"
                    : $"{StartTime:hh:mm tt}";
            }
        }

        public string EndTimeRead
        {
            get
            {
                return StartTime.Day != EndTime.Day
                    ? $"{EndTime:dd/MM/yyyy} ({EndTime:hh:mm tt})"
                    : $"{EndTime:hh:mm tt}";
            }
        }
    }


}
