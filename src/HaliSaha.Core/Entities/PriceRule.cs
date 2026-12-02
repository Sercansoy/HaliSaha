using System;

namespace HaliSaha.Core.Entities
{
    public class PriceRule
    {
        public int Id { get; set; }
        public int PitchId { get; set; }
        public Pitch Pitch { get; set; } = null!;
        public DayOfWeek DayOfWeek { get; set; }
        public int StartHour { get; set; }
        public int EndHour { get; set; }
        public decimal Price { get; set; }
    }
}
