using System;
using System.Collections.Generic;
using System.Text;
using Sejlklubben.engine;
using Sejlklubben.Models;
using Sejlklubben.Repos;

public class UI
{
    Engine engine = new Engine();

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("== Menu ==");
            Console.WriteLine("1.Member data\r\n2.Boat data\r\n3.Booking\r\n4. Event\r\n5. Post");
            int.TryParse(Console.ReadLine(), out int choice);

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
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }

        }
    }

   

    private void BoatMenu()
    {
        try
        {
            Console.WriteLine("1.Add new boat\r\n2.Remove a boat\r\n3.Get all boats\r\n4. Get boat by sail number\r\n5. Log a repair as Fixed\r\n6. Get repairlog from a boat\r\n7. Get all nonresolved repairs from a boat\r\n8. Log a new repair to a boat\r\n9. Mark boat as set off\r\n10. Mark a boat as returned");
            int.TryParse(Console.ReadLine(), out int choice);

            switch (choice)
            {
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    break;
                case 5:
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex);
        }
    }

    private void BookingMenu()
    {
        throw new NotImplementedException();
    }

    private void EventMenu()
    {
        throw new NotImplementedException();
    }

    private void MemberMenu()
    {
        try
        {
            Console.WriteLine("1.Add new member\r\n2.Remove a member\r\n3.Get all accounts\r\n4. Get account by id\r\n5. Edit user");
            int.TryParse(Console.ReadLine(), out int choice);

            switch (choice)
            {
                case 1:
                    AddNewMember();
                    break;
                case 2:
                    engine.RemoveMember(GetIdFromUser());
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine(engine.GetAllMembers());
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Clear();
                    Console.WriteLine(engine.GetMemberById(GetIdFromUser()));
                    Console.ReadKey();
                    break;
                case 5:
                    //mangler implimentering af edit i memberrepo først
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex);
        } 

    }

    private void PostMenu()
    {
        throw new NotImplementedException();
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
            engine.AddNewUser(name, email, number, type);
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


    private int GetIdFromUser()
    {
        int.TryParse(Console.ReadLine(), out int id);
        return id;
    }

}

