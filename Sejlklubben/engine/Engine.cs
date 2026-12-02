using Sejlklubben.Models;
using Sejlklubben.Repos;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sejlklubben.engine;

public class Engine
{
    
    BoatRepo boatRepo = new BoatRepo();
    BookingRepo bookingRepo = new BookingRepo();
    EventRepo eventRepo = new EventRepo();
    MemberRepo memberRepo = new MemberRepo();
    PostRepo postRepo = new PostRepo();



    public void AddNewUser(string name, string email, string number, Member.Type type)
    {
        if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(number))
        {
            memberRepo.AddNewMember(new Member(name, email, number, type));
        }
        else
        {
            throw new NullReferenceException("One or more values are empty can not create user");
        }
    }

    // Spørg MORTEN THE DUDE. The goat. The i am the one. Better than lebron. You know the one the one.
    public void RemoveMember(int id)
    {
        memberRepo.RemoveMember(id);  
    }




}

