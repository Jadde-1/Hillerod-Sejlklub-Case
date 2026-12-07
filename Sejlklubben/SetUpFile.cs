using System;
using System.Collections.Generic;
using System.Text;
using Sejlklubben.Models;
using Sejlklubben.Repos;
using Sejlklubben.engine;
public class SetUpFile
{
    
    public SetUpFile(Engine engine)
    {
        // Boat
        engine.AddNewBoat();
        //Booking
        engine.AddNewBooking();
        //Event
        engine.AddNewEvent();
        //Member
        engine.AddNewMember();
        //Post
        engine.AddNewPost();
    }
}

