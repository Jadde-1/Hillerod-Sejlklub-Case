using System;
using System.Collections.Generic;
using System.Text;
using Sejlklubben.engine;
using Sejlklubben.Models;
using Sejlklubben.Repos;

public class UI
{
    MemberRepo memberRepo = new MemberRepo();
    public UI()
    {

        Run();
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("== Menu ==");
            Console.WriteLine("1.Member");
            int.TryParse(Console.ReadLine(), out int choice);

            switch(choice)
            {
                case 1:
                    AddNewMember();
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Not a choice yet.");
                    break;
            }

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
        Console.WriteLine("1 - Owner \n\r2. - Worker \n\r3. - Sailor \n\rDefault. - Passenger \n\rChoose type of user: ");
        int.TryParse(Console.ReadLine(), out int choice);

        switch (choice)
        {
            case 1:
                type = Member.Type.Owner;
                break;
            case 2:
                type = Member.Type.Worker;
                break;
            case 3:
                type = Member.Type.Sailor;
                break;
            default:
                type = Member.Type.Passenger;
                break;
        }
        // MOVE TO ENGINE
        // We dont check for type since default is passenger so it always has one if you get this far.
        if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(number))
        {
            try
            {
                memberRepo.AddNewMember(new Member(name, email, number, type));
            } catch (ArgumentException ex)
            {
                Console.Clear();
                Console.WriteLine(ex.Message);
                Console.ReadKey();
                Console.Clear();
            }
            catch (Exception ex)
            {
                {
                    Console.WriteLine(ex.Message);
                }

            }

        }

    }

}

