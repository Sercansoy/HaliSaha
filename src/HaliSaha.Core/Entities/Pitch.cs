using HaliSaha.Core.Exceptions;

namespace HaliSaha.Core.Entities
{
    public class Pitch
    {
        public int Id { get; set; }
        public int FacilityId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsIndoor { get; set; }
        public bool IsActive { get; set; } = true;
        public List<PriceRule> PriceRules { get; set; } = new();
        public PriceRule AddPriceRule(DayOfWeek day, int startHour, int endHour, decimal price)
        {
            if (!Enum.IsDefined(day))
            {
                throw new DomainException($"Geçersiz gün değeri: {(int)day}. Gün 0 (Sunday) ile 6 (Saturday) arasında olmalıdır.");
            }
            if(startHour < ReservationRules.FirstStartHour || 
                endHour > ReservationRules.LastStartHour +1 ||
                startHour >= endHour)
            {
                throw new DomainException($"Saat aralığı {ReservationRules.FirstStartHour}:00 ile {ReservationRules.LastStartHour + 1}:00 arasında olmalı ve başlangıç bitişten önce gelmeli.");
            }
            if(price <= 0)
            {
                throw new DomainException("Fiyat sıfır veya negatif olamaz.");
            }
            if(PriceRules.Any(r=> r.DayOfWeek == day && startHour < r.EndHour && r.StartHour < endHour))
            {
                throw new DomainException("Bu gün ve saat aralığı için mevcut bir fiyat kuralıyla çakışma var.");
            }

            var rule = new PriceRule
            {
                DayOfWeek = day,
                StartHour = startHour,
                EndHour = endHour,
                Price = price
            };
            PriceRules.Add(rule);
            return rule;
        }
        public decimal? GetPriceFor(DateTime startTime)
        {
            var rule = PriceRules.FirstOrDefault(r => r.DayOfWeek == startTime.DayOfWeek 
            && startTime.Hour >= r.StartHour 
            && startTime.Hour < r.EndHour);

            return rule?.Price;
        }
    }
}
