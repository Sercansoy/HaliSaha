using HaliSaha.Api.Contracts;
using HaliSaha.Core.Entities;
using HaliSaha.Core.Exceptions;
using HaliSaha.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace HaliSaha.Api.Controllers
{
    [ApiController]
    [Route("api/pitches")]
    public class PitchesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PitchesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id:int}/availability")]
        [AllowAnonymous]
        public async Task<ActionResult<PitchAvailabilityResponse>> GetAvailability(
            int id,
            [FromQuery] DateOnly? date = null)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var targetDay = date ?? today;

            if(targetDay < today || targetDay > today.AddDays(2))
            {
                return BadRequest("Sadece bugün ve sonraki 2 gün sorgulanabilir.");
            }

            var pitch = await _context.Facilities
                .BookablePitches()
                .Include(p=>p.PriceRules)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pitch == null)
            {
                return NotFound();
            }

            var dayStart = targetDay.ToDateTime(TimeOnly.MinValue);
            var dayEnd = dayStart.AddDays(1);

            var bookedStartTimes = await _context.Reservations
                .Where(r => r.PitchId == id
                && r.StartTime >= dayStart
                && r.StartTime < dayEnd
                && r.Status != ReservationStatus.Cancelled)
                .Select(r => r.StartTime)
                .ToListAsync();

            var bookedHours = bookedStartTimes.Select(t => t.Hour).ToHashSet();

            var now = DateTime.Now;
            var slots = new List<AvailabilitySlotResponse>();

            for(var hour = ReservationRules.FirstStartHour; hour<= ReservationRules.LastStartHour; hour++)
            {
                var slotStart = targetDay.ToDateTime(new TimeOnly(hour, 0));
                var price = pitch.GetPriceFor(slotStart);
                if (price == null)
                {
                    continue;
                }
                SlotStatus status;
                
                if (slotStart <= now)
                    status = SlotStatus.Past;
                else if (!ReservationRules.IsWithinBookingWindow(slotStart, now))
                    continue;
                else if (bookedHours.Contains(hour))
                    status = SlotStatus.Booked;
                else
                    status = SlotStatus.Available;

                slots.Add(new AvailabilitySlotResponse(new TimeOnly(hour, 0), status, price.Value));
            }

            return Ok(new PitchAvailabilityResponse(id, targetDay, slots));
        }

        [HttpPost("{id:int}/price-rules")]
        [Authorize(Roles = nameof(UserRole.FacilityOwner))]
        public async Task<ActionResult<List<PriceRuleResponse>>> AddPriceRules(
            int id,
            [FromBody] CreatePriceRulesRequest request)
        {
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            if(request.StartHour >= request.EndHour)
            {
                return BadRequest("Başlangıç saati bitiş saatinden daha erken olmalıdır.");
            }

            if(request.Days.Any(day => !Enum.IsDefined(day)))
            {
                return BadRequest("İsteğiniz bir veya daha fazla geçersiz gün içeriyor.");
            }

            // 2. Sahayı mevcut fiyat kurallarıyla birlikte yükle.
            //    Include olmazsa PriceRules boş gelir ve çakışma kontrolü sessizce devre dışı kalır.
            //    Saha bu kullanıcının tesisinde değilse 404 döner (başkasının sahasının varlığını sızdırmıyoruz).
            var pitch = await _context.Pitches
                .Include(p => p.PriceRules)
                .FirstOrDefaultAsync(p => p.Id == id
                    && _context.Facilities.Any(f => f.Id == p.FacilityId && f.OwnerId == userId));

            if (pitch == null)
            {
                return NotFound();
            }

            // 3. Her gün için kuralı ekle. Biri hata verirse SaveChanges hiç çalışmaz: ya hep ya hiç.
            var addedRules = new List<PriceRule>();
            try
            {
                foreach (var day in request.Days)
                {
                    addedRules.Add(pitch.AddPriceRule(day, request.StartHour, request.EndHour, request.Price));
                }
            }
            catch (DomainException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
            }

            await _context.SaveChangesAsync();

            // 4. 201 Created dön
            var response = addedRules
                .Select(r => new PriceRuleResponse(r.Id, r.DayOfWeek, r.StartHour, r.EndHour, r.Price))
                .ToList();

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}
