using Sejlklubben.Models;
using Sejlklubben.Repos;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Xml.Linq;
using static Sejlklubben.Models.Boat;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sejlklubben.engine;

public class Engine
{
    private BoatRepo boatRepo = new BoatRepo();
    private BookingRepo bookingRepo = new BookingRepo();
    private EventRepo eventRepo = new EventRepo();
    private MemberRepo memberRepo = new MemberRepo();
    private PostRepo postRepo = new PostRepo();
    

    //member methods

    public void AddNewMember(string name, string email, string number, Member.Type type)
    {
        if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(number))
        {
            foreach (Member m in memberRepo.GetAll())
            {
                if (m.Email == name.Trim())
                {
                    throw new ArgumentException("You can not use an already used email: "+ email.Trim());
                } else if (m.Phone == number.Trim())
                {
                    throw new ArgumentException("You can not use an already used phone number: " + number.Trim());
                }
            }
            memberRepo.AddNewMember(new Member(name, email, number, type));
        }
        else
        {
            throw new NullReferenceException("One or more values are empty can not create user");
        }
    }

   
    public void RemoveMember(int id)
    {
        memberRepo.RemoveMember(id);  
    }

    public string GetAllMembers()
    { // Makes the list into a string separated with a new line
        if (memberRepo.GetAll() != null)
        {
            return string.Join("\r\n", memberRepo.GetAll());
        } else
        {
            throw new ArgumentException("No members in list");
        }
        
    }

    public string GetMemberById(int id)
    {
        return memberRepo.GetById(id).ToString();
    }

    public Member GetMember(int id)
    {
        return memberRepo.GetById(id);
    }

    //Boat Methods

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

    public void RemoveBoat(string SailNr)
    {
        if (boatRepo.GetByNr(SailNr) != null)
        {
            boatRepo.RemoveBoat(SailNr);
        } else
        {
            throw new NullReferenceException("Boat with sailnr " + SailNr +" does not exsist.");
        }
    }

    public string GetAllBoats()
    {
        if (boatRepo.GetAll() != null)
        {
            return string.Join("\r\n", boatRepo.GetAll());
        } else
        {
            return "There are no boats in the system";
        }
        
    }

    public string GetBoatById(string id)
    {
        if (!string.IsNullOrWhiteSpace(id) && boatRepo.GetByNr(id) != null)
        {
            return boatRepo.GetByNr(id).ToString();
        } else
        {
            throw new ArgumentException("You need to use an exsisting sail nr");
        }
        
    }
    
    public Boat GetBoat(string id)
    {
        if (boatRepo.GetByNr(id) != null)
        {
            return boatRepo.GetByNr(id);
        } else
        {
            throw new NullReferenceException("Boat with sailnr " + id + " does not exsist.");
        }
        
    }

    public string GetBookableBoatsString(DateTime startTime, DateTime endTime)
    {
        if (boatRepo.GetAllSailable().Count() == 0)
        {
            return "No boats are currently sailable or all boats are reserves for that time";
        }
        else
        {
            // Vi laver en lsite af alle sejlbare både
            List<Boat> boats = boatRepo.GetAllSailable().ToList();
            foreach (Booking b in bookingRepo._bookings)
            {
                if ((startTime <= b.EndDate) && (endTime >= b.StartDate))// hvis tiderne overlapper må den ikke tilbøje båden til listen over både der er tilgængelige
                {
                    boats.Remove(b.Boat);
                }
            }

            return string.Join("\r\n", boats);

        }    
    }



    public bool GetIsBookableBoats(DateTime startTime, DateTime endTime, string sailNr)
    {
        if (string.IsNullOrEmpty(sailNr))
        {
            throw new ArgumentNullException("Sailnr can not be empty");
        } else
        {
            if (!GetBoat(sailNr).IsSailable())
            {
                return false;
            }
            foreach (Booking b in bookingRepo._bookings)
            { // Burde slå fejl hvis der er en booking med samme/overlappende tid hvor det er samme båd men eller ikke og så returnere true.
                if ((startTime <= b.EndDate) && (endTime >= b.StartDate))
                {
                    return false;
                }
            }
        }

        return true;
    }

    public string GetNonSailableBoats()
    {
        if (boatRepo.GetAllNonSailable().Count() == 0)
        {
            return "No boats are currently in a nonsailable state";
        }else
        {
            return string.Join("\r\n", boatRepo.GetAllNonSailable());
        }
    }

    public string GetMissingBoats()
    {
        string boatsMissing = "";
        TimeSpan time = TimeSpan.Zero;
        foreach (Booking b in bookingRepo.GetBookings())
        {
            time = b.EndDate - DateTime.Now;
            if (!b.Boat.IsAtBay && time.Minutes > 15)
            {
                boatsMissing += b.ToString() + "\r\n";
            }
        }
        return boatsMissing;
    }

    public int SailableCount()
    {
        return boatRepo.GetAllSailable().Count();
    }

    public int GetAmountMissingBoats()
    {
        int amount = 0;
        TimeSpan time = TimeSpan.Zero;
        foreach (Booking b in bookingRepo.GetBookings())
        {
            time = b.EndDate - DateTime.Now;
            if (!b.Boat.IsAtBay && time.Minutes > 15)
            {
                amount++;
            }
        }
        return amount;
    }

    public void FixedBoat(string sailNr, int id)
    {
        boatRepo.FixedBoat(sailNr, id);
    }

    public int GetAllRepairsCount(string sailNr)
    {
        return boatRepo.GetAllRepairsCount(sailNr);
    }

    public string GetAllRepairs(string SailNr)
    {
        return string.Join("", boatRepo.GetAllRepairs(SailNr).ToString());
    }

    public string GetAllNonResolvedRepairs(string SailNr)
    {
        return string.Join("\r\n", boatRepo.GetAllNonResolved(SailNr).ToString());
    }

    public void AddNewRepair(string sailNr, string description)
    {
        boatRepo.AddNewRepair(sailNr, description);
    }

    public void SetOffBoat(string sailNr)
    {
        boatRepo.SetOffBoat(sailNr);
    }

    public void ReturnBoat(string sailNr, int id)
    {
        boatRepo.ReturnBoat(sailNr);
        bookingRepo.MarkReturnDate(id);
    }

    //Booking Methods

    public void AddNewBooking(Member member, DateTime startDate, DateTime endDate, Boat boat)
    {
        bookingRepo.AddNewBooking(new Booking(member, startDate, endDate, boat));
    }

    public string GetBookings()
    {
        return string.Join("\r\n", bookingRepo.GetBookings());
    }

    public void RemoveBooking(int id)
    {
        bookingRepo.RemoveBooking(id);
    }

    public string GetBookingToStringById(int id)
    {
        return string.Join("\r\n", bookingRepo.GetBookingById(id).ToString());
    }
    public Booking GetBookingById(int id)
    {
        return bookingRepo.GetBookingById(id);
    }

    public void SetNewBookingDates(int id, DateTime start, DateTime end)
    {
        bookingRepo.SetNewDates(id, start, end);
    }

    public void ChangeBookingBoat(int id, string boatNr)
    {
        Boat boat = boatRepo.GetByNr(boatNr);
        bookingRepo.EditBookingBoat(id, boat);
    }

    //Post methods
    public void AddNewPost(string header, string text, int id)
    {
        if (!string.IsNullOrEmpty(header) && !string.IsNullOrEmpty(text) && memberRepo.GetById(id) != null)
        {
            postRepo.AddNewPost(new Post(header, text, memberRepo.GetById(id)));
        }
        else
        {
            throw new NullReferenceException("One or more values are empty can not create post");
        }
    }

    public void RemovePost(int id)
    {
        postRepo.RemovePost(id);
    }

    public string GetPosts()
    {
        if (postRepo.GetAll() != null)
        {
            return string.Join("\r\n", postRepo.GetAll());
        }
        else
        {
            return "There are no posts in the system";
        }
    }


    public string GetPostsById(int id)
    {
        return postRepo.GetById(id).ToString();
    }

    // Event metods

    public void AddNewEvent(string header, string description, DateTime startDate, DateTime endDate)
    {           
        if (!string.IsNullOrEmpty(header) && !string.IsNullOrEmpty(description))
        {
            if (startDate > DateTime.Now && endDate > DateTime.Now && endDate > startDate)
            {
                eventRepo.AddNewEvent(new Event(header, description, startDate, endDate));
            } else
            {
                throw new NullReferenceException("Post date can not be earliere than now and start date can not be after end date");
            }    
        }
        else
        {
            throw new NullReferenceException("One or more values are empty can not create post");
        }
    }

    public void RemoveEvent(int id)
    {
        eventRepo.RemoveEvent(id);
    }

    public string GetAllEvents()
    {
        if (eventRepo.GetAll() != null)
        {
            return string.Join("\r\n", eventRepo.GetAll());
        }
        else
        {
            return "There are no events in the system";
        }
    }

    public string GetEventById(int id)
    {
        return eventRepo.GetById(id).ToString();
    }
    public Event GetEvent(int id)
    {
        return eventRepo.GetById(id);
    }

    public string GetAllEventAttendees(Event currentEvent)
    {
        string membersInEvent = "";
        for(int i = 0; i < currentEvent.AttendeesCount ;i++)
        {
            membersInEvent += "(" + i + "/" + currentEvent.AttendeesCount + ")" + currentEvent.GetAttendee(i).ToString();
        }
        return membersInEvent;
    }
}