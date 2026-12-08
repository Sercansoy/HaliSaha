using HaliSaha.Core.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HaliSaha.IntegrationTests
{
    public class ReservationConcurrencyTests : IClassFixture<SqlServerFixture>
    {
        private readonly SqlServerFixture _fixture;

        public ReservationConcurrencyTests(SqlServerFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task AyniSahaVeSaate_IkiEsZamanliRezervasyon_SadeceBiriKaydedilir()
        {
            using var context = _fixture.CreateContext();

            var player = new User
            {
                FullName = "Test Oyuncu",
                Email = "sahip@test.com",
                Role = UserRole.Player
            };

            var facility = new Facility
            {
                Name = "Test Tesis",
                City = "İstanbul",
                Owner = player,
            };

            facility.Approve();

            var pitch = facility.AddPitch("Saha 1", false);

            context.Facilities.Add(facility);
            await context.SaveChangesAsync();

            var startTime = DateTime.Today.AddDays(1).AddHours(19);

            async Task<bool> ReservasyonYap()
            {
                using var ctx = _fixture.CreateContext();
                ctx.Reservations.Add(new Reservation
                {
                    PitchId = pitch.Id,
                    UserId = player.Id,
                    StartTime = startTime,
                    CreatedAt = DateTime.Now
                });

                try
                {
                    await ctx.SaveChangesAsync();
                    return true;
                }
                catch(DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601})
                {
                    return false;
                }
            }
            var sonuclar = await Task.WhenAll(ReservasyonYap(), ReservasyonYap());

            Assert.Single(sonuclar, s => s);

            using var kontrolContext = _fixture.CreateContext();
            var kayitSayisi = await kontrolContext.Reservations
                .CountAsync(r=> r.PitchId == pitch.Id && r.StartTime == startTime);

            Assert.Equal(1, kayitSayisi);
        }
    }
}