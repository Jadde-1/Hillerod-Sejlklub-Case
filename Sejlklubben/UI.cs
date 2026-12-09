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
                        engine.ReturnBoat(Console.ReadLine());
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
        if (!string.IsNullOrEmpty(sailNumber) && !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(motor)) {
            engine.AddNewBoat(sailNumber, name, motor, boatLength, constructionYear, type);
        } else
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
                "6.Exit menu");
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
            Console.WriteLine("1.Add new event\r\n" +
                "2.Remove an event\r\n" +
                "3.Get all events\r\n" +
                "4.Get event by id\r\n" +
                "5.Edit event\r\n" +
                "6.Exit menu");
            int.TryParse(Console.ReadLine(), out int choice);

            switch (choice)
            {
                case 1:
                    AddNewBooking();
                    break;
                case 2:
                    engine.RemoveBooking(GetIdFromUser());
                    break;
                case 3:
                    Console.WriteLine(engine.GetBookings());
                    break;
                case 4: // Add error handeling
                    Console.WriteLine(engine.GetBookingById(GetIdFromUser()));
                    break;
                case 5:
                    
                    break;
                case 6:
                    continueRunning = false;
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }
        }
    }

    private void AddNewBooking()
    {
        Console.Clear();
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
            // need help setting date via input ##########################################################
        }
        
        Console.Clear();
        Console.Write("Hvor mange timer vil du leje båden? ");
        if (!int.TryParse(Console.ReadLine(), out int hours) || hours <= 0)
        {
            Console.WriteLine("Skriv et positivt antal timer.");
            Console.ReadKey();
            return;
        }
        DateTime endTime = startTime.AddHours(hours);
        Console.Clear();
        Console.WriteLine("What boat do you want(sail nr):");
        Boat boat = engine.GetBoat(Console.ReadLine());
        
        if (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("Please write a number.");
            Console.ReadKey();
        }
        
        if (member != null && startTime > DateTime.Now && endTime > startTime && boat != null)
        {
            engine.AddNewBooking(member, startTime, endTime, boat);
        }
        else
        {
            throw new NullReferenceException();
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
                case 4: // Add error handeling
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
        try
        {
            Event eventChoice;
            int.TryParse(Console.ReadLine(), out int id);
            Console.WriteLine(engine.GetAllMembers());
            Console.Write("Choice: ");
            eventChoice = engine.GetEvent(id);

            switch (_intChoice)
            {
                case 1:
                    eventChoice.NewHeader(Console.ReadLine());
                    break;
                case 2:
                    eventChoice.NewDescription(Console.ReadLine());
                    break;
                case 3:
                    DateTime.TryParse(Console.ReadLine(), out DateTime newTime);
                    eventChoice.ChangeStartDate(newTime);
                    break;
                case 4:
                    DateTime.TryParse(Console.ReadLine(), out newTime);
                    eventChoice.ChangeEndDate(newTime);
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
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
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
            Console.WriteLine("1.Add new member\r\n2.Remove a member\r\n3.Get all accounts\r\n4.Get account by id\r\n5.Edit user\r\n6.Exit menu");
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
    #endregion



    #region Post Menu

    internal class Program
    {
        private bool continueRunning = true;
        private PostRepo _postRepo = new PostRepo();
        static void Main(string[] args)
        {
            Program program = new Program();
            program.PostMenu();
        }
        private void PostMenu()
    {
        while (continueRunning)
        {
            Console.WriteLine("\n--- POST MENU ---");
            Console.WriteLine("1. Opret et nyt opslag");
            Console.WriteLine("2. Vis alle opslag");
            Console.WriteLine("3. Find opslag via dit medlemsID");
            Console.WriteLine("4. Slet opslaget");
            Console.WriteLine("5. Afslut!");

            Console.Write("\nVælg: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CreatePost();
                    break;

                case "2":
                    ShowAllPosts();
                    break;

                case "3":
                    ShowPostById();
                    break;

                case "4":
                    DeletePost();
                    break;

                case "5":
                    continueRunning = false;
                    break;

                default:
                    Console.WriteLine("Dette er et ugyldigt valg.");
                    break;
            }
        }
    }
    #endregion
        private void CreatePost()
        {
            Console.Write("Indtast overskrift: ");
            string header = Console.ReadLine();

            Console.Write("Indtast tekst: ");
            string text = Console.ReadLine();

            Console.WriteLine("Indtast venligstmedlem ID: ");
            int memberId = GetIdFromUser();

            Member member = null;

            if (member == null)
            {
                Console.WriteLine("Medlemmet kunne ikke findes.");
                return;
            }
            Post post = new Post(header, text, member);

            _postRepo.AddNewPost(post);

            Console.WriteLine("Opslaget er oprettet!");
        }

        #region Show All Posts

        private void ShowAllPosts()
        {
            List<Post> posts = _postRepo.GetAll();

            if (posts.Count == 0)
            {
                Console.WriteLine("Der findes ingen opslag, prøv noget andet.");
                return;
            }

            foreach (Post post in posts)
            {
                Console.WriteLine(post);
            }
        }
        #endregion
        #region Show Post By ID

        private void ShowPostById()
        {
            Console.Write("Indtast opslagets ID: ");
            int id = GetIdFromUser();

            try
            {
                Post post = _postRepo.GetById(id);
                Console.WriteLine(post);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        #endregion
        #region Delete Post

        private void DeletePost()
        {
            Console.Write("Indtast ID på opslaget: ");
            int id = GetIdFromUser();

            try
            {
                _postRepo.RemovePost(id);
                Console.WriteLine("Opslag slettet!");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        #endregion
        #region Get ID From User

        private int GetIdFromUser()
        {
            int id;

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("Dette er ugyldigt ID. Du skal prøve igen!: ");
            }

            return id;
        }
        #endregion
    }
}

