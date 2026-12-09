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
            new DateTime(2027, 6, 10, 12, 0, 0),
            new DateTime(2027, 6, 10, 16, 0, 0)
        );

        engine.AddNewEvent(
            "Hyggesejlads",
            "Fælles sejltur for klubbens medlemmer",
            new DateTime(2027, 7, 15, 12, 0, 0),
            new DateTime(2027, 7, 15, 17, 0, 0)
        );

        engine.AddNewEvent(
            "Arbejdsdag",
            "Vedligeholdelse af klubbens både",
            new DateTime(2027, 4, 20, 10, 0, 0),
            new DateTime(2027, 4, 20, 15, 0, 0)
        );



        // Booking
        engine.AddNewBooking(
            engine.GetMember(0),
            new DateTime(2027, 5, 10, 12, 0, 0),
            new DateTime(2027, 5, 10, 17, 0, 0),
            engine.GetBoat("DAN323")
        );

        engine.AddNewBooking(
            engine.GetMember(1),
            new DateTime(2027, 5, 9, 12, 0, 0),
            new DateTime(2027, 5, 9, 18, 0, 0),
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