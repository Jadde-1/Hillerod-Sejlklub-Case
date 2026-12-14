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

        [Fact]

        public void AddBoat_AddingSameBoatTwice_ThrowArgumentException()
        {
            BoatRepo repo = new BoatRepo();

            Boat boat = new Boat("DAK1234", "Åse", "V12 Yammaha", 50, 2005, Boat.BoatType.Yacht);

            repo.AddNewBoat(boat);

            Assert.Throws<ArgumentException>(() => repo.AddNewBoat(boat));

        }

        [Fact]

        public void NewRepair_AddNewRepairToMaintenenceLog_CountOne()
        {
            Boat boat = new Boat("DAK1234", "Åse", "V12 Yammaha", 50, 2005, Boat.BoatType.Yacht);

            boat.NewRepair("Real good error");

            if (boat.GetMaintenenceLog().Count > 0)
            {
                Assert.True(true, "Atlest one in repo");
            } else
            {
                Assert.False(true, "No repair was added to repo");
            } 
        }

        [Fact]

        public void Fixed_FixARepair_ReturnTrue()
        {
            Boat boat = new Boat("DAK1234", "Åse", "V12 Yammaha", 50, 2005, Boat.BoatType.Yacht);

            boat.NewRepair("Real good error");
            boat.Fixed(boat.GetMaintenenceLog()[0].Id);

            if (boat.GetMaintenenceLog()[0].IsFixed == true)
            {
                Assert.True(true, "Repair was fixed");
            }
            else
            {
                Assert.False(true, "Repair was not fixed");
            }
        }

        [Fact]
        public void Fixed_FailToFixARepair_ThrowArgumentOutOfRangeException()
        {
            Boat boat = new Boat("DAK1234", "Åse", "V12 Yammaha", 50, 2005, Boat.BoatType.Yacht);

            boat.NewRepair("Real good error");

            Assert.Throws<ArgumentOutOfRangeException>(() => boat.Fixed(13));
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


    public class MemberTests
    {
        [Theory]
        [InlineData("aa.a@dk")]
        [InlineData("aa@a.dk")]
        [InlineData("aa@aa.k")]
        [InlineData("aa@a.dk")]
        [InlineData("a@aa.dk")]

        public void Email_CreateEmail_ThrowArgumentException(string email)
        {
            Assert.Throws<ArgumentException>(() => new Member("Barbara0", email, "12345678", Member.Type.Passenger));
        }

        [Theory]
        [InlineData("aa.aa@aa.dk")]
        [InlineData("aa@aa.dk")]
        [InlineData("sgio.hsgnæst.rbgsbohaa@aodbænbdjn.bdnjbgba.kojidfgnbnbgggbfnj")]
        [InlineData("a a@aa.dk")]
        [InlineData("aa@a                a.dk")]
        [InlineData("a a @ a a . d k")]

        public void Email_CreateEmail_DontThrowArgumentException(string email)
        {
            try
            {
                new Member("Barbara", email, "12345678", Member.Type.Passenger);
            }
            catch (ArgumentException ex)
            {
                Assert.Fail("Oh no we got an error boooh: " + ex.Message);
            }

            catch (Exception ex)
            {
                Assert.Fail("I dont evean wanna know how this happend");
            }
        }
    }

   
}




//Oprette og administrere medlemmer, både og forskellige begivenheder i klubben
//ændre medlemmer og deres data stuff
//Book en båd og angi tid
//Skal kunne se hvilke både der er ude på vandet
//



