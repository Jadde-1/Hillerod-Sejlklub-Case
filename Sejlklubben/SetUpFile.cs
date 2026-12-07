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
        engine.AddNewBoat(new Boat());
        //Booking
        engine.AddNewBooking(new Booking());
        //Event
        engine.AddNewEvent(new Event());
        //Member
        engine.AddNewMember(new Member());
        //Post
        engine.AddNewPost(new Post());
    }
}

