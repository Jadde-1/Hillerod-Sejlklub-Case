using System;
using System.Collections.Generic;
using System.Text;

namespace Sejlklubben.Models;

public class Booking
{
    private static int _numbers;
    private int _id;
    private Member _member;
    private DateTime _startDate;
    private DateTime _endDate;
    private DateTime _returnDate;
    private Boat _boat;

    public Booking(Member member, DateTime startDate,
                   DateTime endDate, Boat boat)
    {
        if (!boat.IsSailable())
        {
            throw new InvalidOperationException("The boat is has repairs that needs to be fixed");
        }
        _id = _numbers++;
        _member = member;
        _startDate = startDate;
        _endDate = endDate;
        _boat = boat;
    }

    public int Id => _id;
    public Member Member => _member;
    public DateTime StartDate => _startDate;
    public DateTime EndDate => _endDate;
    public Boat Boat => _boat;
    public DateTime ReturnDate => _returnDate;

    public void SetStartDate(DateTime startDate)
    {
        _startDate = startDate;
    }

    public void SetEndDate(DateTime endDate)
    {
        _endDate = endDate;
    }
    // Vi har flere metoder end vi bruger? Kunne være gode hvis hvis vi implementerede dem fuldt ud.
    public void SetReturnDate(DateTime returnDate)
    {
        _returnDate = returnDate;
    }

    public TimeSpan GetDuration()
    {
        return _endDate - _startDate;
    }

    public void ChangeBoat(Boat boat)
    {
        _boat = boat;
    }

    public override string ToString()
    {
        return $"Booking ID: {_id}, Member: {_member}, " +
               $"Start: {_startDate}, End: {_endDate}, Boat: {_boat}";
    }
}


