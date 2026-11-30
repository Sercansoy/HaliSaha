
namespace HaliSaha.Core.Entities
{
    public static class ReservationRules
    {
        public const int FirstStartHour = 12;
        public const int LastStartHour = 22;
        public const int SlotDurationMinutes = 60;
        public const int MaxBookingHours = 48;

        public static bool IsWithinBookingWindow(DateTime startTime, DateTime now)
        {
            return startTime > now && startTime <= now.AddHours(MaxBookingHours);
        }
    }
    
}
