using System;
using Sejlklubben.Models;
using Sejlklubben.Repos;
using Sejlklubben.engine;

public class SetUpFile
{
    public SetUpFile(Engine engine)
    {
        // Member
        engine.AddNewMember(
            "Peter Hansen",
            "peter@example.com",
            "12345678",
            (Member.Type)0
        );

        engine.AddNewMember(
            "Liam Svendsen",
            "Liam.s@example.com",
            "23456789",
            (Member.Type)3
        );

        engine.AddNewMember(
            "Gert Andersen",
            "GAndersen@example.com",
            "34567890",
            (Member.Type)4
        );

        // Boat
        engine.AddNewBoat(
            "DEN123",
            "Havfruen",
            "Yamaha",
            8,
            2015,
            (Boat.BoatType)0
        );

        engine.AddNewBoat(
            "DTK543",
            "Ann",
            "Yamaha",
            3,
            2010,
            (Boat.BoatType)1
        );

        engine.AddNewBoat(
            "DAN323",
            "Lisa",
            "Yamaha",
            4,
            2024,
            (Boat.BoatType)0
        );

        // Event
        engine.AddNewEvent(
            "Sommerfrokost",
            "Sommerfrokost for klubbens medlemmer",
            DateTime.Today.AddYears(2027).AddMonths(2).AddDays(10).AddHours(10),
            DateTime.Today.AddYears(2027).AddMonths(2).AddDays(11).AddHours(15)
        );

        engine.AddNewEvent(
            "Sommerfrokost",
            "Sommerfrokost for klubbens medlemmer",
            DateTime.Today.AddYears(2027).AddMonths(5).AddDays(10).AddHours(12),
            DateTime.Today.AddYears(2027).AddMonths(5).AddDays(10).AddHours(17)
        );



        // Booking
        engine.AddNewBooking(
            engine.GetMember(0),
            DateTime.Today.AddYears(2027).AddMonths(5).AddDays(10).AddHours(12),
            DateTime.Today.AddYears(2027).AddMonths(5).AddDays(10).AddHours(17),
            engine.GetBoat("DAN323")
        );

        engine.AddNewBooking(
            engine.GetMember(1),
            DateTime.Today.AddYears(2027).AddMonths(5).AddDays(9).AddHours(12),
            DateTime.Today.AddYears(2027).AddMonths(5).AddDays(9).AddHours(18),
            engine.GetBoat("DTK543")
        );

        // Post
        engine.AddNewPost(
             "Velkommen",
             "Velkommen til Hillerød Sejlklub",
             1
         );
    }
}