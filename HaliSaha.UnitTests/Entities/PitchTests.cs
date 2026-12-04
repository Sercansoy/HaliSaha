using HaliSaha.Core.Entities;
using HaliSaha.Core.Exceptions;

namespace HaliSaha.UnitTests.Entities
{
    public class PitchTests
    {
        [Fact]
        public void AddPriceRule_OverlappingSameDay_ThrowsDomainException()
        {
            var pitch = new Pitch();
            pitch.AddPriceRule(DayOfWeek.Monday, 18, 22, 1500);

            Assert.Throws<DomainException>(() =>
                pitch.AddPriceRule(DayOfWeek.Monday, 20, 23, 1500));
        }

        [Fact]
        public void AddPriceRule_AdjacentSameDay_AddsRule()
        {
            var pitch = new Pitch();
            pitch.AddPriceRule(DayOfWeek.Monday, 18, 22, 1500);

            var rule = pitch.AddPriceRule(DayOfWeek.Monday, 12, 18, 1000);

            Assert.NotNull(rule);
            Assert.Equal(2, pitch.PriceRules.Count);
        }

        [Fact]
        public void AddPriceRule_DifferentDay_AddsRule()
        {
            var pitch = new Pitch();
            pitch.AddPriceRule(DayOfWeek.Monday, 18, 22, 1500);

            var rule = pitch.AddPriceRule(DayOfWeek.Tuesday, 20, 23, 1500);

            Assert.NotNull(rule);
            Assert.Equal(2, pitch.PriceRules.Count);
        }

        [Fact]
        public void AddPriceRule_BeforeFirstStartHour_ThrowsDomainException()
        {
            var pitch = new Pitch();

            Assert.Throws<DomainException>(() =>
                pitch.AddPriceRule(DayOfWeek.Monday, 11, 14, 1000));
        }

        [Fact]
        public void AddPriceRule_StartHourEqualsEndHour_ThrowsDomainException()
        {
            var pitch = new Pitch();

            Assert.Throws<DomainException>(() =>
                pitch.AddPriceRule(DayOfWeek.Monday, 15, 15, 1000));
        }

        [Fact]
        public void AddPriceRule_ZeroPrice_ThrowsDomainException()
        {
            var pitch = new Pitch();

            Assert.Throws<DomainException>(() =>
                pitch.AddPriceRule(DayOfWeek.Monday, 12, 16, 0));
        }

        [Fact]
        public void AddPriceRule_InvalidDay_ThrowsDomainException()
        {
            var pitch = new Pitch();
            var InvalidDay = (DayOfWeek)7;

            Assert.Throws<DomainException>(() =>
            pitch.AddPriceRule(InvalidDay, startHour: 18, endHour: 22, price: 1500));
        }
    }
}
