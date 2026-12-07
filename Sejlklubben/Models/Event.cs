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

    public int Id
    {
        get { return _id; }
    }

    // Constructor
    public Event(string header, string description,
        DateTime startDate, DateTime endDate)
    {
        _id = id++;
        _header = header;
        _description = description;
        _startDate = startDate;
        _endDate = endDate;
        _attendees = new List<Member>();
    }

    public List<Member> GetAttendees()
    {
        return _attendees;
    }


    public void NewHeader(string header)
    {
        _header = header;
    }

    public void AddAttendee(Member member)
    {
        _attendees.Add(member);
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

