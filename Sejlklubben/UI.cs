using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Sejlklubben.engine;
using Sejlklubben.Models;
using Sejlklubben.Repos;

public class UI
{
    private Engine engine = new Engine();
    int _intChoice;
    string _stringChoice = "";
    bool continueRunning = true;
    bool subContinueRunning = true;

    #region Stat menu
    public void Run()
    {
        SetUpFile setUp = new SetUpFile(engine);
        while (true)
        {
            subContinueRunning = true;
            continueRunning = true;
            Console.Clear();
            Console.WriteLine("== Menu ==");
            Console.WriteLine("1.Member data\r\n" +
                "2.Boat data\r\n" +
                "3.Booking\r\n" +
                "4.Event\r\n" +
                "5.Post\r\n" +
                "6.Exit program");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Please write a number.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 1:
                    MemberMenu();
                    break;
                case 2:
                    BoatMenu();
                    break;
                case 3:
                    BookingMenu();
                    break;
                case 4:
                    EventMenu();
                    break;
                case 5:
                    PostMenu();
                    break;
                case 6:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Not a valid choice ony 1-6");
                    Console.ReadKey();
                    break;
            }

        }
    }

    #endregion

    #region Boat menu
    private void BoatMenu()
    {
        while (continueRunning)
        {
            Console.Clear();
            Console.WriteLine("1.Add new boat\r\n" +
            "2.Remove a boat\r\n" +
            "3.Get all boats\r\n" +
            "4.Get boat by id\r\n" +
            "5.Mark boat as set off\r\n" +
            "6.Mark boat as returned\r\n" +
            "7.Maintenence\r\n" +
            "8. Exit menu");


            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Please write a number.");
                Console.ReadKey();
                continue;
            }

            Console.Clear();
            switch (choice)
            {
                case 1:
                    try
                    {
                        AddNewBoat();
                    }
                    catch (NullReferenceException ex)
                    {
                        Console.Clear();
                        Console.WriteLine(ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.Clear();
                        Console.WriteLine(ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.Clear();
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 2:
                    try
                    {
                        Console.Clear();
                        engine.RemoveBoat(engine.GetBoatById(Console.ReadLine()));
                    }
                    catch (NullReferenceException ex)
                    {
                        Console.Clear();
                        Console.WriteLine(ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.Clear();
                        Console.WriteLine(ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.Clear();
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine(engine.GetAllBoats());
                    break;
                case 4:
                    try
                    {
                        Console.WriteLine(engine.GetBoatById(Console.ReadLine()));
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 5:
                    try
                    {
                        engine.SetOffBoat(Console.ReadLine());
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 6:
                    try
                    {
                        Console.WriteLine("Please write ID of booking related to boat");
                        engine.ReturnBoat(Console.ReadLine(),GetIdFromUser());
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 7:
                    BoatIssues();
                    break;
                case 8:
                    continueRunning = false;
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }
            Console.ReadKey();
        }
    }

    public void AddNewBoat()
    {
        Console.Clear();
        Console.WriteLine("Name of new boat:");
        string name = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Sailnumber of new boat:");
        string sailNumber = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Motor of new boat:");
        string motor = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Length of new boat:");
        int.TryParse(Console.ReadLine(), out int boatLength);
        Console.Clear();
        Console.WriteLine("Construction year of new boat:");
        int.TryParse(Console.ReadLine(), out int constructionYear);
        Console.Clear();
        Boat.BoatType type;
        Console.WriteLine("1 - Sailboat \n\r" +
            "2. - Jetski \n\r" +
            "3. - Yacht \n\r" +
            "Default. - Fishing Boat \n\r" +
            "Choose type of boat: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("Please write a number.");
            Console.ReadKey();
        }
        switch (choice)
        {
            case 1:
                type = Boat.BoatType.Sailboat;
                break;
            case 2:
                type = Boat.BoatType.Jetski;
                break;
            case 3:
                type = Boat.BoatType.Yacht;
                break;
            default:
                type = Boat.BoatType.FishingBoat;
                break;
        }
        if (!string.IsNullOrEmpty(sailNumber) && !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(motor))
        {
            engine.AddNewBoat(sailNumber, name, motor, boatLength, constructionYear, type);
        }
        else
        {
            throw new NullReferenceException();
        }
    }

    private void BoatIssues()
    {
        while (subContinueRunning)
        {
            Console.Clear();
            Console.WriteLine("== Boat menu ==\r\n");

            Console.WriteLine("1.Mark resolved\n" +
                "2.Log a repair\n" +
                "3.List unfinished issues for a boat\n" +
                "4.List all issues ever for a boat\n" +
                "5.List all boat with unfinished issues\n" +
                "6.Log Maintenence(Still Sailable)\n" +
                "7.Exit menu");
            int.TryParse(Console.ReadLine(), out int choice);
            switch (choice)
            {
                case 1:// mark resolved
                    Console.WriteLine("To mark enter sail nr.");
                    string sailNr = Console.ReadLine();
                    Console.WriteLine("Plaese enter a description for error/issue:");
                    engine.FixedBoat(sailNr, _intChoice);
                    break;
                case 2: // Make 
                    Console.WriteLine("To list all issues with boat enter sail nr.");
                    sailNr = Console.ReadLine();
                    Console.WriteLine("Plaese enter a description for error/issue:");
                    engine.AddNewRepair(sailNr, Console.ReadLine());
                    break;
                case 3:// List unfinished issues for boat
                    Console.WriteLine("To list all issues with a boat enter sail nr.");
                    engine.GetAllNonResolvedRepairs(Console.ReadLine());
                    break;
                case 4:// list all issues for boat
                    Console.WriteLine("To list all issues past and present with a boat enter sail nr.");
                    engine.GetAllRepairs(Console.ReadLine());
                    break;
                case 5:// List all boat with unfinished issues
                    engine.GetNonSailableBoats();
                    break;
                case 6:
                    Console.WriteLine("To list all issues with boat enter sail nr.");
                    sailNr = Console.ReadLine();
                    Console.WriteLine("Plaese enter a description for error/issue:");
                    engine.AddNewRepair(sailNr, Console.ReadLine());
                    engine.FixedBoat(sailNr, engine.GetAllRepairsCount(sailNr));
                    break;
                case 7:
                    subContinueRunning = false;
                    break;
                default:
                    break;
            }
        }
    }
    #endregion

    #region Booking menu
    private void BookingMenu()
    {
        while (continueRunning)
        {
            Console.Clear();
            if (engine.GetAmountMissingBoats() != 0)
            {
                Console.WriteLine("!!!= (" + engine.GetAmountMissingBoats() + ") BOATS ARE NOT RETURNED IN TIME =!!!");
            }
            Console.WriteLine("1.Add new Booking\r\n" +
                "2.Remove a booking\r\n" +
                "3.Get all bookings\r\n" +
                "4.Get booking by id\r\n" +
                "5.Edit booking\r\n" +
                "6.Start booking\r\n" +
                "7.End Booking\r\n" +
                "8.Exit menu");
            if (engine.GetAmountMissingBoats() != 0)
            {
                Console.WriteLine("9. See late boats");
            }
            int.TryParse(Console.ReadLine(), out int choice);
            Console.Clear();
            switch (choice)
            {
                case 1:
                    try
                    {
                        AddNewBooking();
                    } catch (ArgumentNullException ex)
                    {
                        Console.WriteLine(ex.Message);
                    } catch (Exception ex)
                    {
                        Console.WriteLine(ex.StackTrace);
                    }
                    
                    break;
                case 2:
                    try
                    {
                        engine.RemoveBooking(GetIdFromUser());
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    break;
                case 3:
                    Console.WriteLine(engine.GetBookings());
                    break;
                case 4: // Add error handeling
                    try
                    {
                        Console.WriteLine(engine.GetBookingById(GetIdFromUser()));
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 5:
                    EditEvent();
                    break;
                case 6:
                    Console.WriteLine("What booking should be marked active?");
                    Booking booking = engine.GetBookingById(GetIdFromUser());
                    booking.Boat.SetOff();
                    break;
                case 7:
                    Console.WriteLine("What booking should be marked ended?");
                    booking = engine.GetBookingById(GetIdFromUser());
                    booking.SetReturnDate();
                    booking.Boat.ReturnToBay();
                    break;
                case 8:
                    continueRunning = false;
                    break;
                case 9:
                    if (engine.GetAmountMissingBoats() != 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine(engine.GetMissingBoats());
                    }
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }
            Console.ReadKey();
        }
    }

    private void AddNewBooking()
    {
        Console.Clear();
        if (engine.SailableCount() == 0)
        {
            throw new Exception("Sorry no boats are available at this time.");
        }
        Console.WriteLine("Enter id of member");
        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("Please write a number.");
            Console.ReadKey();
        }
        Member member = engine.GetMember(choice);

        Console.Clear();
        Console.WriteLine("What date and time do you want to rent (dd-mm-yyyy hh:mm):");
        string date = Console.ReadLine();
        if (!DateTime.TryParse(date, out DateTime startTime))
        {
            throw new ArgumentException("date was not entered correctly");
        }

        Console.Clear();
        Console.Write("How many hours would you like to book the boat for? ");
        if (!int.TryParse(Console.ReadLine(), out int hours) || hours <= 0)
        {
            throw new ArgumentOutOfRangeException("Cannot enter a negative amount");
        }
        DateTime endTime = startTime.AddHours(hours);
        Console.Clear();


        Console.WriteLine(engine.GetBookableBoatsString(startTime, endTime)); // Printe alle tilgængelige både ud som ikke har fejl m.m.

        Console.WriteLine("(If no boats are available write 'Exit')\r\nWhat boat do you want(sail nr):");
        Boat boat;
        while (true)
        {
            string sailNr = Console.ReadLine();
            if (sailNr == "Exit")
            {
                Console.WriteLine("Press a key to continue...");
                return; // Stop a booking process and go back
            }
            else if (engine.GetIsBookableBoats(startTime, endTime, sailNr))
            {
                boat = engine.GetBoat(sailNr);
                break;
            }
        }

        

        if (member != null && startTime > DateTime.Now && endTime > startTime && boat != null)
        {
            engine.AddNewBooking(member, startTime, endTime, boat);
        }
        else
        {
            throw new NullReferenceException("One or more items are not filled out correct");
        }
    }
    #endregion

    #region Event menu
    private void EventMenu()
    {
        while (continueRunning)
        {
            Console.Clear();
            Console.WriteLine("1.Add new event\r\n" +
                "2.Remove an event\r\n" +
                "3.Get all events\r\n" +
                "4.Get event by id\r\n" +
                "5.Edit event\r\n" +
                "6.Exit menu");
            int.TryParse(Console.ReadLine(), out int choice);
            Console.Clear();
            switch (choice)
            {
                case 1:
                    AddNewEvent();
                    break;
                case 2:
                    engine.RemoveEvent(GetIdFromUser());
                    break;
                case 3:
                    Console.WriteLine(engine.GetAllEvents());
                    break;
                case 4:
                    int.TryParse(Console.ReadLine(), out _intChoice);
                    Console.WriteLine(engine.GetEventById(_intChoice));
                    break;
                case 5:
                    EditEvent();
                    break;
                case 6:
                    continueRunning = false;
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }
            Console.ReadKey();
        }
    }

    private void EditEvent()
    {
        Event eventChoice;
        int.TryParse(Console.ReadLine(), out int id);
        Console.WriteLine(engine.GetAllMembers());
        Console.Write("Choice: ");
        eventChoice = engine.GetEvent(id);

        switch (_intChoice)
        {
            case 1:
                try
                {
                    eventChoice.NewHeader(Console.ReadLine());
                }
                catch (ArgumentException)
                {
                    Console.WriteLine();
                }
                break;
            case 2:
                try
                {
                    eventChoice.NewDescription(Console.ReadLine());
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;
            case 3:
                DateTime.TryParse(Console.ReadLine(), out DateTime newTime);
                try
                {
                    eventChoice.ChangeStartDate(newTime);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;
            case 4:
                DateTime.TryParse(Console.ReadLine(), out newTime);
                try
                {
                    eventChoice.ChangeEndDate(newTime);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;
            case 5:
                Console.Clear();
                Member memberChoice;
                int.TryParse(Console.ReadLine(), out id);
                Console.WriteLine(engine.GetAllMembers());
                Console.Write("Choice: ");
                memberChoice = engine.GetMember(id);
                eventChoice.AddAttendee(memberChoice);
                break;
            case 6:
                Console.Clear();
                int.TryParse(Console.ReadLine(), out id);
                Console.WriteLine(engine.GetAllEventAttendees(eventChoice));
                Console.Write("Choice: ");
                memberChoice = engine.GetMember(id);
                eventChoice.RemoveAttendee(memberChoice);
                break;
            default:
                Console.WriteLine("Not a valid choice.");
                break;
        }
    }

    private void AddNewEvent()
    {
        Console.Clear();
        Console.WriteLine("Header:");
        string header = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Description:");
        string description = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Date and time for start of the event:");
        DateTime.TryParse(Console.ReadLine(), out DateTime startDate);
        Console.Clear();
        Console.WriteLine("Date and time for end of the event:");
        DateTime.TryParse(Console.ReadLine(), out DateTime endDate);

        if (!string.IsNullOrEmpty(header) && !string.IsNullOrEmpty(description))
        {
            engine.AddNewEvent(header, description, startDate, endDate);
        }
        else
        {
            throw new ArgumentException("Header and description can not be empty");
        }
    }
    #endregion

    #region Member Menu
    private void MemberMenu()
    {
        while (continueRunning)
        {
            Console.Clear();
            Console.WriteLine("1.Add new member\r\n" +
                "2.Remove a member\r\n" +
                "3.Get all accounts\r\n" +
                "4.Get account by id\r\n" +
                "5.Edit user\r\n" +
                "6.Exit menu");
            int.TryParse(Console.ReadLine(), out int choice);
            Console.Clear();
            switch (choice)
            {
                case 1:
                    AddNewMember();
                    break;
                case 2:
                    engine.RemoveMember(GetIdFromUser());
                    break;
                case 3:
                    Console.WriteLine(engine.GetAllMembers());
                    break;
                case 4: // Add error handeling
                    Console.WriteLine(engine.GetMemberById(GetIdFromUser()));
                    break;
                case 5:
                    // EditUser
                    EditMember();
                    break;
                case 6:
                    continueRunning = false;
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }
            Console.ReadKey();
        }

    }

    private void EditMember()
    {
        try
        {
            while (subContinueRunning)
            {
                Console.Clear();
                Member memberChoice;
                int.TryParse(Console.ReadLine(), out int id);
                Console.WriteLine(engine.GetAllMembers());
                Console.Write("Choice: ");
                memberChoice = engine.GetMember(id);

                Console.Clear();
                Console.WriteLine("");
                int.TryParse(Console.ReadLine(), out int _intChoice);

                switch (_intChoice)
                {
                    case 1:
                        memberChoice.EditName(Console.ReadLine());
                        break;
                    case 2:
                        memberChoice.EditEmail(Console.ReadLine());
                        break;
                    case 3:
                        memberChoice.EditNumber(Console.ReadLine());
                        break;
                    case 4:
                        Console.WriteLine("Not implemented");
                        // memberChoice.ChangePassword(currentPAssword, newPassWord);
                        break;
                    case 5:
                        subContinueRunning = false;
                        break;
                    default:
                        Console.WriteLine("Not a valid choice.");
                        break;
                }
                Console.ReadKey();
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }


    private void AddNewMember()
    {
        Console.Clear();
        Console.WriteLine("Name of new user:");
        string name = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Email of new user:");
        string email = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Format as 00112233 or 00 11 22 33 is valid\n\rPhoneNumber of new user:");
        string number = Console.ReadLine();
        Console.Clear();
        Member.Type type;
        Console.WriteLine("1 - Owner \n\r2. - Admin \n\r3. - Sailor \n\rDefault. - Passenger \n\rChoose type of user: ");
        int.TryParse(Console.ReadLine(), out int choice);

        switch (choice)
        {
            case 1:
                type = Member.Type.Owner;
                break;
            case 2:
                type = Member.Type.Admin;
                break;
            case 3:
                type = Member.Type.Sailor;
                break;
            default:
                type = Member.Type.Passenger;
                break;
        }
        try
        {
            engine.AddNewMember(name, email, number, type);
        }
        catch (ArgumentException ex)
        {
            Console.Clear();
            Console.WriteLine(ex.Message);
            Console.ReadKey();
            Console.Clear();
        }
        catch (NullReferenceException ex)
        {
            Console.Clear();
            Console.WriteLine(ex.Message);
            Console.ReadKey();
            Console.Clear();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
    #endregion

    #region Post Menu

    private void PostMenu()
    {
        while (continueRunning)
        {
            Console.Clear();
            Console.WriteLine("\n--- POST MENU ---");
            Console.WriteLine("1.Make new post");
            Console.WriteLine("2.View all posts");
            Console.WriteLine("3.Find all post by a user");
            Console.WriteLine("4.Delete post");
            Console.WriteLine("5.Exit menu!");

            Console.Write("\nChoice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CreatePost();
                    break;

                case "2":
                    Console.WriteLine(engine.GetPosts());
                    break;

                case "3":
                    Console.WriteLine(engine.GetPostsById(GetIdFromUser()));
                    break;

                case "4":
                    engine.RemovePost(GetIdFromUser());
                    break;

                case "5":
                    continueRunning = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice!.");
                    break;
            }
            Console.ReadKey();
        }
    }
    private void CreatePost()
    {
        Console.Write("Choose a header: ");
        string header = Console.ReadLine();

        Console.Write("Write text: ");
        string text = Console.ReadLine();

        Console.WriteLine("Write your account id: ");
        int memberId = GetIdFromUser();

        if (!string.IsNullOrEmpty(header) && !string.IsNullOrEmpty(text))
        {
            engine.AddNewPost(header, text, memberId);
        }
        Console.WriteLine("Post made!");
    }


    #endregion

    #region Get ID From User
    private int GetIdFromUser()
    {
        int id;
        Console.WriteLine("Enter a number:");
        while (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.Write("Dette er ugyldigt ID. Du skal prøve igen!: ");
        }
        return id;
    }
    #endregion
}


