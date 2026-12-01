using HaliSaha.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HaliSaha.UnitTests.Entities
{
    public class ReservationRulesTests
    {
        private static readonly DateTime Now = new(2026, 12, 1, 15, 0, 0);

        [Fact]
        public void IsWithinBookingWindow_StartTimeInPast_ReturnsFalse()
        {
            var startTime = Now.AddHours(-1);

            var result = ReservationRules.IsWithinBookingWindow(startTime, Now);

            Assert.False(result);
        }

        [Fact]
        public void IsWithinBookingWindow_StartTimeEqualsNow_ReturnsFalse()
        {
            var startTime = Now;

            var result = ReservationRules.IsWithinBookingWindow(startTime, Now);

            Assert.False(result);
        }

        [Fact]
        public void IsWithinBookingWindow_StartTimeOneMinuteAfterNow_ReturnsTrue()
        {
            var startTime = Now.AddMinutes(1);

            var result = ReservationRules.IsWithinBookingWindow(startTime, Now);

            Assert.True(result);
        }

        [Fact]
        public void IsWithinBookingWindow_StartTimeExactlyAtMaxHours_ReturnsTrue()
        {
            var startTime = Now.AddHours(ReservationRules.MaxBookingHours);

            var result = ReservationRules.IsWithinBookingWindow(startTime, Now);

            Assert.True(result);
        }

        [Fact]
        public void IsWithinBookingWindow_StartTimeOneMinuteAfterMaxHours_ReturnsFalse()
        {
            var startTime = Now.AddHours(ReservationRules.MaxBookingHours).AddMinutes(1);

            var result = ReservationRules.IsWithinBookingWindow(startTime, Now);

            Assert.False(result);
        }
    }
}
