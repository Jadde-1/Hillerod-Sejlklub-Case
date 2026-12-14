using System;
using System.Collections.Generic;
using System.Text;
using Sejlklubben.Models;

namespace Sejlklubben.Repos;

public class BookingRepo
{
    public List<Booking> _bookings;

    public BookingRepo()
    {
        _bookings = new();
    }

    public List<Booking> GetBookings()
    {
        return _bookings.ToList();
    }

    public void AddNewBooking(Booking booking)
    {
        _bookings.Add(booking);
    }

    public void RemoveBooking(int id)
    {
        Booking booking = _bookings.FirstOrDefault(x => x.Id == id);
        if (booking != null)
        {
            _bookings.Remove(booking);
        }
        else
        {
            throw new ArgumentOutOfRangeException("Booking is not in repo");
        }
    }

    public void EditBookingBoat(int id, Boat boat)
    {
        Booking booking = _bookings.FirstOrDefault(x => x.Id == id);
        if (booking != null)
        {
            booking.ChangeBoat(boat);
        }
        else
        {
            throw new ArgumentException("Booking is not in repo");
        }

    }

    public Booking GetBookingById(int id)
    {
        Booking booking = _bookings.FirstOrDefault(x => x.Id == id);
        if (booking != null)
        {
            return booking;
        }
        else
        {
            throw new ArgumentException("Booking is not in repo");
        }
    }

    public void SetNewDates(int id, DateTime start, DateTime end)
    {
        Booking booking = _bookings.FirstOrDefault(x => x.Id == id);
        //TimeSpan time = end-start;
        if (booking != null)
        {
            if(end > start )
            {
                booking.SetStartDate(start);
                booking.SetEndDate(end); 
            } else
            {
                throw new ArgumentOutOfRangeException("Start and end date are too close");
            }
        }
        else
        {
            throw new ArgumentException("Booking is not in repo");
        }
    }

    public void MarkReturnDate(int id)
    {
        Booking booking = _bookings.FirstOrDefault(x => x.Id == id);
        if (booking != null)
        {
            booking.SetReturnDate();
        }
        else
        {
            throw new ArgumentException("Booking is not in repo");
        }
    }

    public override string ToString()
    {
        return string.Join("\r\n", _bookings);
    }
}

