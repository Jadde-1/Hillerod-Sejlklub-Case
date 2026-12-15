using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Sejlklubben.Models;

public class Member
{
    private static int id = 0;
    private int _id;
    private string _name = "";
    private string _passwordHash = "";
    private string _email = "";
    private string _number = "";
    private DateTime _created;

    public enum Type { Owner, Admin, Sailor, Passenger}
    private Type _type;

    public Member(string name, string email, string number, Type type)
    {
        // Validering af input
        if (!IsValidName(name))
        {
            throw new ArgumentException("Invalid name: ", name);
        }
        if (!IsValidEmail(email))
        {
            throw new ArgumentException("Invalid email: ", email);
        }

        if (!IsValidNumber(number))
        {
            throw new ArgumentException("Invalid phone number: ", number);
        }

        _id = id++;
        _name = name;
        _email = RemoveSpacesMail(email);
        _number = RemoveSpacesNum(number);
        _created = DateTime.Now;
        _type = type;
    }

    // Getters

    public int Id { get { return _id; } }
    public string Email { get { return _email; } }
    public string Phone { get { return _number; } }



    // Edit ----

    public void EditName(string newName)
    {
        if (IsValidName(newName))
        {
            _name = newName;
        }
        else
        {
            throw new ArgumentException("Invalid name.", newName);
        }
    }

    public void EditEmail(string newEmail)
    {
        if (IsValidEmail(newEmail))
        {
            _email = newEmail;
        }
        else
        {
            throw new ArgumentException("Invalid email.", newEmail);
        }
    }

    public void EditNumber(string newNumber)
    {
        if (IsValidNumber(newNumber))
        {
            _number = RemoveSpacesNum(newNumber);
        }
        else
        {
            throw new ArgumentException("Invalid phone number: ", newNumber);
        }
    }

    public override string ToString()
    {
        return "Id: "+ _id +" - Name: " + _name + " - Email: " + _email + " - Tlf: " + _number + " - Created: " + _created;
    }



    // Checks/Validation -----

    private static bool IsValidName(string name)
    { // We look thru the whole string
        foreach (char c in name)
        {
            // We check if a name is valid. Names does not include numbers so we make sure it dose not have them.
            if (!char.IsLetter(c) && c != ' ' && c != '-')
            {
                return false;
            }
        }
        return true;
    }

    

    private bool IsValidEmail(string email)
    {
        // We remove any spaces if any.
        if (email == null) { return false; }
        email = RemoveSpacesMail(email);
        // Here we can use IndexIf to find the first and last char of a type and compare the
        // placemnt so if there are more than one they wont be palces the same palce and we can handel it.
        // https://www.geeksforgeeks.org/c-sharp/c-sharp-string-indexof-method-set-1/
        foreach (char c in email)
        {
            if (!char.IsLetterOrDigit(c) && c != '.' && c != '@')
            {
                return false;
            }
        }

        if (email.Length - email.LastIndexOf('.') >= 3 // Checks if there are at lease two letter after the . fx .dk .com
        && (email.LastIndexOf('.') - email.IndexOf('@') >= 3) // Checks if there are space between the @ & . fx @food.com
        && char.IsLetterOrDigit(email[0]) && char.IsLetterOrDigit(email[1]) // Check is there are at lease two letters or nums in the front of the email
        && email.IndexOf('@') == email.LastIndexOf('@')) //checks they are in the correct order @ then.
        { // If the email follow the pattern we approve the email.
            return true;
        }
        return false;
    }
    // Simpler email validator: https://code-maze.com/csharp-validate-email-address/

    private bool IsValidNumber(string number)
    {// A numer wither need to be 00000000 so eight caracters or with spaces after each pair. 00 00 00 00 so if it dosen match is we cant process it.
        if (number.Length == 8 || number.Length == 11)
        {
            foreach (char c in number)
            { // We chech if its valid so other chars than spaces and numbers are flaged.
                if (!char.IsNumber(c) && c != ' ')
                {
                    return false;
                }
            }
        }
        else
        {
            return false;
        }
        return true;
    }

    private string RemoveSpacesNum(string number)
    {
        string newNumber = "";
        for (int i = 0; i < number.Length; i++)
        { // If char is not at number skip it and wait for a num to add to new string 
            if (char.IsNumber(number[i]))
            {
                newNumber += number[i];
            }
        } // return new number no spaces
        return newNumber;
    }

    private string RemoveSpacesMail(string number)
    {
        string newNumber = "";
        for (int i = 0; i < number.Length; i++)
        { // If char is not at number skip it and wait for a num to add to new string 
            if (char.IsLetterOrDigit(number[i]) || number[i] == '.' || number[i] == '@')
            {
                newNumber += number[i];
            }
        } // return new number no spaces
        return newNumber;
    }
}