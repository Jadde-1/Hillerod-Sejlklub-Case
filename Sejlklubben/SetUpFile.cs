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

        // Boat
        engine.AddNewBoat(
            "DEN123",
            "Havfruen",
            "Yamaha",
            8,
            2015,
            (Boat.BoatType)0
        );

        // Event
        engine.AddNewEvent(
            "Sommerfrokost",
            "Sommerfrokost for klubbens medlemmer",
            DateTime.Today.AddDays(10).AddHours(12),
            DateTime.Today.AddDays(10).AddHours(16)
        );

        // Booking
        // Tilføjes, når vi kan hente Member og Boat
        // som objekter fra Engine.

        // Post
        // engine.AddNewPost(
        //     "Velkommen",
        //     "Velkommen til Hillerød Sejlklub",
        //     1
        // );
    }
}

















//{

//    public SetUpFile(Engine engine)
//    {
//        // Boat
//        engine.AddNewBoat();
//        //Booking
//        engine.AddNewBooking();
//        //Event
//        engine.AddNewEvent();
//        //Member
//        engine.AddNewMember();
//        //Post
//        engine.AddNewPost();
//    }
//}


