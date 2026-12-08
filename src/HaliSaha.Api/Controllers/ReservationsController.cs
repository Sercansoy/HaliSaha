using HaliSaha.Api.Contracts;
using HaliSaha.Core.Entities;
using HaliSaha.Core.Exceptions;
using HaliSaha.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;

namespace HaliSaha.Api.Controllers
{
    [ApiController]
    [Route("api/reservations")]
    public class ReservationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservationsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        [Authorize(Roles = nameof(UserRole.Player))]
        public async Task<ActionResult<ReservationResponse>> GetReservation(int id)
        {
            // 1. Token'dan giriş yapan kullanıcının Id'sini al
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if(!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            // 2. Rezervasyonu id ile veritabanında bul
            var reservation = await _context.Reservations.FirstOrDefaultAsync(x=>x.Id == id);

            // 3. Yoksa VEYA başkasına aitse 404 dön
            if(reservation == null || reservation.UserId != userId)
            {
                return NotFound();
            }

            // 4. ReservationResponse'a çevirip dön
            var response = new ReservationResponse
            {
                Id = reservation.Id,
                PitchId = reservation.PitchId,
                StartTime = reservation.StartTime,
                Status = reservation.Status,
                Price = reservation.Price,
                CancellationReason = reservation.CancellationReason
            };

            return Ok(response);
        }

        [HttpPost("{id}/cancel")]
        [Authorize]
        public async Task<IActionResult> CancelReservation(int id , CancelReservationRequest request)
        {
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if(!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var now = DateTime.Now;

            var reservation = await _context.Reservations
                .Include(x => x.Pitch)
                .FirstOrDefaultAsync(r => r.Id == id);

            if(reservation is null)
            {
                return NotFound();
            }
            try 
            { 
                if (User.IsInRole(nameof(UserRole.FacilityOwner)))
                {
                    var ownerId = await _context.Facilities
                        .Where(f => f.Id == reservation.Pitch.FacilityId)
                        .Select(f => f.OwnerId)
                        .FirstAsync();

                    if(ownerId!= userId)
                
                    return NotFound();

                    reservation.CancelByOwner(now, request.Reason!);
                }
                else if (User.IsInRole(nameof(UserRole.Player)))
                {
                    if (reservation.UserId != userId)
                        return NotFound();

                    reservation.CancelByPlayer(now);
                }
                else
                {
                    return Forbid();
                }
            }
            catch(DomainException ex)
            {
                return BadRequest(ex.Message);
            }

            await _context.SaveChangesAsync();
            return NoContent();
            
        }
        

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Player))]
        public async Task<ActionResult<ReservationResponse>> CreateReservation(CreateReservationRequest request)
        {
            // 1. Token'dan kullanıcının Id'sini al
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if(!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            // 2. Saha var mı, aktif mi, tesisi onaylı mı? Değilse 404
            //    (Onay bekleyen tesisin varlığını dışarıya göstermiyoruz.)
            var pitch = await _context.Facilities
                .BookablePitches()
                .Include(p => p.PriceRules)
                .FirstOrDefaultAsync(p => p.Id == request.PitchId);

            if(pitch == null)
            {
                return NotFound();
            }

            // 3. Saat kontrolleri, hepsi 400:
            //    rezervasyon penceresinde mi?
            var now = DateTime.Now;

            if(!ReservationRules.IsWithinBookingWindow(request.StartTime, now))
            {
                return BadRequest($"Rezervasyon en fazla {ReservationRules.MaxBookingHours} saat sonrası için yapılabilir ve geçmişte olamaz.");
            }

            //    - tam saat mi? (dakika ve saniye 0 olmalı)
            if(request.StartTime.Minute != 0 || request.StartTime.Second  != 0)
            {
                return BadRequest("Başlangıç saati tam saat olmalıdır");
            }
            if (request.StartTime.Hour < ReservationRules.FirstStartHour || request.StartTime.Hour > ReservationRules.LastStartHour)
            {
                return BadRequest($"Rezervasyon başlangıç saati {ReservationRules.FirstStartHour} ile {ReservationRules.LastStartHour} saati arasında olmalıdır");
            }
            var price = pitch.GetPriceFor(request.StartTime);
            if(price == null)
            {
                return BadRequest("Bu saat için fiyat belirlenmemiş");
            }

            // 4. Yeni Reservation nesnesi oluştur
            //    (UserId token'dan, durum Bekliyor, oluşturulma zamanı şu an)
            var reservation = new Reservation
            {
                PitchId = request.PitchId,
                StartTime = request.StartTime,
                UserId = userId,
                CreatedAt = now,
                Price = price
            };
            // 5. Kaydet
            _context.Reservations.Add(reservation);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 })
            {
                return Conflict("Bu saha ve saat için zaten bir rezervasyon mevcut.");
            }

            // 6. 201 dön: CreatedAtAction ile GetReservation'a işaret et
            var response = new ReservationResponse
            {
                Id = reservation.Id,
                PitchId = reservation.PitchId,
                StartTime = reservation.StartTime,
                Status = reservation.Status,
                Price = reservation.Price,
                CancellationReason = reservation.CancellationReason
            };

            return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, response);
        }

        [HttpGet("my")]
        [Authorize(Roles = nameof(UserRole.Player))]
        public async Task<ActionResult<List<ReservationResponse>>> GetMyReservation()
        {
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if(!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var reservations = await _context.Reservations
                .Where(x => x.UserId == userId)
                .OrderByDescending(r => r.StartTime)
                .Select(r => new ReservationResponse
                {
                    Id = r.Id,
                    StartTime = r.StartTime,
                    PitchId = r.PitchId,
                    Status = r.Status,
                    Price = r.Price,
                    CancellationReason = r.CancellationReason
                }).ToListAsync();

            return Ok(reservations);
        }
        
    }
}
