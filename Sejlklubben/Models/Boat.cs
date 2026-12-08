using System;
using System.Collections.Generic;
using System.Text;

namespace Sejlklubben.Models;

public class Boat
{
    private string _sailNumber;
    private string _name;
    private string _motor;
    private int _boatLength;
    private int _constructionYear;
    private List<Repair> _maintenenceLog;
    private BoatType _type;
    private bool _isAtBay;

    public Boat(string sailNumber, string name, string motor, int boatLength, int constructionYear, BoatType type)
    {
        if(sailNumber.Length >= 8)
        {
            throw new ArgumentOutOfRangeException("Sail number length too long");
        }
        _sailNumber = sailNumber;
        _name = name;
        _motor = motor;
        _boatLength = boatLength;
        _constructionYear = constructionYear;
        _type = type;
        _maintenenceLog = new();
        _isAtBay = true;
    }

    public string SailNumber { get { return _sailNumber; } }
    public string Name { get { return _name; } }
    public string Motor { get { return _motor; } }
    public int BoatLength { get { return _boatLength; } }
    public int ConstructionYear { get { return _constructionYear; } }
    public BoatType Type { get { return _type; } }
    public bool IsAtBay {  get { return _isAtBay; } }

    public bool IsSailable()
    {
        bool isSailable = true;
        foreach(Repair repair in _maintenenceLog)
        {
            if(repair.IsFixed == false)
            {
                isSailable = false;
                break;
            }
        }
        return isSailable;
    }

    public void NewRepair(string description)
    {
        Repair repair = new Repair(description);
        _maintenenceLog.Add(repair);
    }

    public List<Repair> GetMaintenenceLog()
    {// return copy not the real deal
        return _maintenenceLog;
    }

    public void Fixed(int id)
    {
        Repair repair = _maintenenceLog.FirstOrDefault(x => x.Id == id);
        if (repair != null)
        {
            repair.Fixed();
        } else
        {
            throw new ArgumentOutOfRangeException("Repair with this ID does not exist");
        }
    }

    public void HasReturned()
    {
        _isAtBay = true;
    }

    public void HasSetOff()
    {
        _isAtBay = false;
    }

    public override string ToString()
    {
        return $"Sail Number: {_sailNumber}, Name: {_name}, Motor: {_motor}, Boat Length: {_boatLength}, Construction year: {_constructionYear}, Type: {_type}";
    }
    public enum BoatType { Sailboat, Jetski, Yacht, FishingBoat}
}

