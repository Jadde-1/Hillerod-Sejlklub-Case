using Sejlklubben.Models;
using Sejlklubben.Repos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using static Sejlklubben.Models.Boat;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sejlklubben.engine;

public class Engine
{
    
    private BoatRepo boatRepo = new BoatRepo();
    private BookingRepo bookingRepo = new BookingRepo();
    private EventRepo eventRepo = new EventRepo();
    private MemberRepo memberRepo = new MemberRepo();
    private PostRepo postRepo = new PostRepo();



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


    public void AddNewBoat(string sailNumber, string name, string motor, int boatLength, int constructionYear, Boat.BoatType type)
    {
        if (!string.IsNullOrEmpty(sailNumber) && !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(motor))
        {
            boatRepo.AddNewBoat(new Boat(sailNumber, name, motor, boatLength, constructionYear, type));
        }
        else
        {
            throw new NullReferenceException("One or more values are empty can not create boat");
        }
    }



}

