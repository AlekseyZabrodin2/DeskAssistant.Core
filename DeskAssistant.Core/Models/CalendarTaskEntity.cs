using CommunityToolkit.Mvvm.ComponentModel;

namespace DeskAssistant.Core.Models
{
    public partial class CalendarTaskEntity : ObservableObject
    {

        [ObservableProperty]
        public partial string Id { get; set; }

        [ObservableProperty]
        public partial string Name { get; set; }
        [ObservableProperty]
        public partial string Description { get; set; }

        [ObservableProperty]
        public partial DateTime? CreatedDate { get; set; }
        [ObservableProperty]
        public partial DateOnly DueDate { get; set; }
        [ObservableProperty]
        public partial TimeSpan? DueTime { get; set; }
        [ObservableProperty]
        public partial TimeSpan ReminderTime { get; set; }
        [ObservableProperty]
        public partial bool NotificationIsOn { get; set; }
        [ObservableProperty]
        public partial DateTime? CompletedDate { get; set; }

        [ObservableProperty]
        public partial PrioritiesLevelEnum Priority { get; set; }
        [ObservableProperty]
        public partial string Category { get; set; }
        [ObservableProperty]
        public partial string Tags { get; set; }
        [ObservableProperty]
        public partial TaskStatusEnum Status { get; set; }

        [ObservableProperty]
        public partial bool IsCompleted { get; set; }
        [ObservableProperty]
        public partial bool IsRecurring { get; set; }
        [ObservableProperty]
        public partial string RecurrencePattern { get; set; }

        [ObservableProperty]
        public partial TimeSpan? Duration { get; set; }

    }
}
