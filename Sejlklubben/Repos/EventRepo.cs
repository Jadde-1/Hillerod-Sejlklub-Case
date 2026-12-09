using System;
using System.Collections.Generic;
using System.Text;
using Sejlklubben.Models;

namespace Sejlklubben.Repos;

public class EventRepo
{
    private List<Event> _events = new List<Event>();

    public void AddNewEvent(Event newEvent)
    {
        _events.Add(newEvent);
    }
   
    public void RemoveEvent(int id)
    {
        Event e = GetById(id);
        _events.Remove(e);
    }

    public List<Event> GetAll()
    {
        return new List<Event>(_events);
    }

    public Event GetById(int id)
    {
        foreach (Event e in _events)
        {
            if (e.Id == id)
            {
                return e;
            }
        }

        throw new Exception("Event not found");
    }

    public override string ToString()
    {
        return string.Join("\n", _events);
    }
}

//NOTE TIL JASPER OG JOHANNES I SKAL LAVE EN EDIT METODE KUN JER!!