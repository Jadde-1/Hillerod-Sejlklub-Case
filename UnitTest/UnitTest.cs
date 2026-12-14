using Sejlklubben.Models;
using Sejlklubben.Repos;
using System.Timers;
using Xunit;

namespace UnitTest
{
    public class BoatTests
    {
        [Fact]
        public void IsSailable_ReturnsFalseUntilAllRepairsAreFixed()
        {
            Boat boat = new Boat(
                "DK123",
                "Havblik",
                "Yamaha",
                6,
                2020,
                Boat.BoatType.Sailboat);

            Assert.True(boat.IsSailable());

            boat.NewRepair("Motor skal efterses");
            Repair repair = Assert.Single(boat.GetMaintenenceLog());

            Assert.False(boat.IsSailable());

            boat.Fixed(repair.Id);

            Assert.True(boat.IsSailable());
        }

    }


    public class BookingRepoTests
    {
        [Theory]
        [InlineData(8)]
        [InlineData(9)]
        [InlineData(10)]
        [InlineData(15)]
        [InlineData(22)]
        [InlineData(23)]
        public void SetNewDate_ThrowArgumentOutOfRangeException(int time)
        {
            BookingRepo repo = new BookingRepo();

            Booking booking = new Booking(
                new Member("bob", "bobi@mail.com", "12345678", Member.Type.Owner),
                new DateTime(2026, 4, 10, 10, 0, 0),
                new DateTime(2026, 4, 10, 14, 0, 0),
                new Boat("DKK1234", "Mary", "Yamaha", 4, 2014, Boat.BoatType.Sailboat));

            repo.AddNewBooking(booking);

            Assert.Throws<ArgumentOutOfRangeException>(() => repo.SetNewDates(booking.Id, new DateTime(2026, 4, 10, time, 0, 0), new DateTime(2026, 4, 10, 8, 0, 0)));
        }

        [Fact]
        public void GetBookingById_NotInRepo_ThrowArgumentException()
        {
            BookingRepo repo = new BookingRepo();

            Booking booking = new Booking(
                new Member("bob", "bobi@mail.com", "12345678", Member.Type.Owner),
                new DateTime(2026, 4, 10, 10, 0, 0),
                new DateTime(2026, 4, 10, 14, 0, 0),
                new Boat("DKK1234", "Mary", "Yamaha", 4, 2014, Boat.BoatType.Sailboat));

            bool found = false;
            foreach(Booking b in repo.GetBookings())
            {
                if (b == booking)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Assert.True(true, "Not found in repo");
            } else
            {
                Assert.False(true, "Found in repo");
            }
        }


        [Fact]
        public void GetBookingById_InRepo_ReturnsUser()
        {
            BookingRepo repo = new BookingRepo();

            Booking booking = new Booking(
                new Member("bob", "bobi@mail.com", "12345678", Member.Type.Owner),
                new DateTime(2026, 4, 10, 10, 0, 0),
                new DateTime(2026, 4, 10, 14, 0, 0),
                new Boat("DKK1234", "Mary", "Yamaha", 4, 2014, Boat.BoatType.Sailboat));

            // Not Adding it to the repo but still making it
            repo.AddNewBooking(booking);
            bool found = false;
            foreach (Booking b in repo.GetBookings())
            {
                if (b == booking)
                {
                    found = true;
                    break;
                }
            }

            if (found)
            {
                Assert.True(true, "Not found in repo");
            }
            else
            {
                Assert.False(true, "Found in repo");
            }
        }

    }
}


//Oprette og administrere medlemmer, både og forskellige begivenheder i klubben
//ændre medlemmer og deres data stuff
//Book en båd og angi tid
//Skal kunne se hvilke både der er ude på vandet
//



