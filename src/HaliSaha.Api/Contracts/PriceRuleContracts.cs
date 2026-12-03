using HaliSaha.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace HaliSaha.Api.Contracts
{
    public record CreatePriceRulesRequest(
        [Required, MinLength(1)] List<DayOfWeek> Days,
        [Range(ReservationRules.FirstStartHour, ReservationRules.LastStartHour)] int StartHour,
        [Range(ReservationRules.FirstStartHour + 1, ReservationRules.LastStartHour + 1)] int EndHour,
        [Range(0.01, 999999.99)] decimal Price);

    public record PriceRuleResponse(
        int Id,
        DayOfWeek DayOfWeek,
        int StartHour,
        int EndHour,
        decimal Price);
}
