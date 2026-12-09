using System;
using System.Collections.Generic;
using System.Text;

namespace Sejlklubben.Models;

public class Event
{
    public static int id;
    private int _id;
    private string _header;
    private string _description;
    private DateTime _startDate;
    private DateTime _endDate;
    private List<Member> _attendees;
    public int AttendeesCount { get { return _attendees.Count; } }

    public int Id
    {
        get { return _id; }
    }

    // Constructor
    public Event(string header, string description,
        DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException("Start date can not be after end date");
        }
        _id = id++;
        _header = header;
        _description = description;
        _startDate = startDate;
        _endDate = endDate;
        _attendees = new List<Member>();
    }


    public List<Member> GetAttendees()
    {
        return new List<Member>( _attendees);
    }

    public Member GetAttendee(int id)
    {
        return _attendees[id];
    }

    public void NewHeader(string header)
    {
        if (!string.IsNullOrEmpty(header))
        {
            _header = header;
        } else
        {
            throw new ArgumentException("The header can not be null or empty");
        }
        
    }

    public void AddAttendee(Member member)
    {
        _attendees.Add(member);
    }

    public void RemoveAttendee(Member member)
    {
        if (member != null)
        {
            _attendees.Remove(member);
        }
    }

    public void ChangeStartDate(DateTime newTime)
    {
        if (_endDate > newTime)
        {
            _startDate = newTime;
        } else
        {
            throw new ArgumentException("Can not change time to after end date must be earliere than " + _endDate);
        }  
    }

    public void ChangeEndDate(DateTime newTime)
    {
        if (_startDate < newTime)
        {
            _endDate = newTime;
        }
        else
        {
            throw new ArgumentException("Can not change time to before start date " + _startDate);
        }
    }
    public void NewDescription(string input)
    {
        if (!string.IsNullOrEmpty(input))
        {
            _description = input;
        }
        else { throw new ArgumentException("Input can not be empty or null"); }
    }


    public override string ToString()
    {
        return $"ID: {_id}\n" +
               $"Titel: {_header}\n" +
               $"Beskrivelse: {_description}\n" +
               $"Start: {_startDate}\n" +
               $"Slut: {_endDate}\n" +
               $"Antal deltagere: {_attendees.Count}";
    }
}