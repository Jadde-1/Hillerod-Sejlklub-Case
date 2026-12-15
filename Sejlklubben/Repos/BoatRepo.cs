using System;
using System.Collections.Generic;
using System.Text;
using Sejlklubben.Models;

namespace Sejlklubben.Repos;

public class BoatRepo
{
    private List<Boat> _boats;
    public BoatRepo()
    {
        _boats = new();
    }

    public void AddNewBoat(Boat boat)
    {
        if (!_boats.Contains(boat))
        {
            _boats.Add(boat);
        } else
        {
            throw new ArgumentException("Boat is already in repo");
        }
    }

    public void RemoveBoat(string SailNr)
    {
        Boat boat = _boats.FirstOrDefault(x => x.SailNumber == SailNr);
        if (boat != null)
        {
            _boats.Remove(boat);
        }
        else { throw new ArgumentException("Boat is not in repo"); }
    }

    public List<Boat> GetAll()
    {
        return new List<Boat>(_boats);
    }

    public Boat GetByNr(string SailNr)
    {
        Boat boat = _boats.FirstOrDefault(x => x.SailNumber == SailNr);
        if (boat != null)
        {
            return boat;
        } else { throw new ArgumentException("Boat is not in repo"); }
    }

    public void FixedBoat(string SailNr, int id)
    {
        Boat boat = _boats.FirstOrDefault(x => x.SailNumber == SailNr);
        if (boat != null)
        {
            boat.Fix(id);
        }
        else { throw new ArgumentException("Boat is not in repo"); }
    }

    public int GetAllRepairsCount(string SailNr)
    {
        return _boats.FirstOrDefault(x => x.SailNumber == SailNr).GetMaintenenceLog().Count;
    }

    public List<Repair> GetAllRepairs(string SailNr)
    {
        Boat boat = _boats.FirstOrDefault(x => x.SailNumber == SailNr);
        List<Repair> repairs = new();
        if (boat != null)
        {
            repairs = boat.GetMaintenenceLog();
        }
        else { throw new ArgumentException("Boat is not in repo"); }

        return repairs;
    }
    public List<Repair> GetAllNonResolved(string SailNr)
    {
        Boat boat = _boats.FirstOrDefault(x => x.SailNumber == SailNr);
        List<Repair> repairs = new();
        List<Repair> nonResolved = new();
        if (boat != null)
        {
            repairs = boat.GetMaintenenceLog();
            foreach (Repair repair in repairs) 
            {
                if(repair.IsFixed == false) 
                {
                    nonResolved.Add(repair);
                }
            }
        }
        else { throw new ArgumentException("Boat is not in repo"); }

        return nonResolved;
    }

    public void AddNewRepair(string sailNr, string description)
    {
        Boat boat = _boats.FirstOrDefault(x => x.SailNumber == sailNr);
        if(boat!= null)
        {
            boat.NewRepair(description);
        }
        else { throw new ArgumentException("Boat is not in repo"); }
    }
    public List<Boat> GetAllSailable()
    {
        List<Boat> boats = new();
        foreach (Boat boat in _boats)
        {
            if (boat.IsSailable())
            {
                boats.Add(boat);
            }
        }
        return boats;
    }
    public List<Boat> GetAllNonSailable()
    {
        List<Boat> boats = new();
        foreach (Boat boat in _boats)
        {
            if (!boat.IsSailable())
            {
                boats.Add(boat);
            }
        }
        return boats;
    }
    public void SetOffBoat(string sailNr)
    {
        Boat boat = _boats.FirstOrDefault(x => x.SailNumber == sailNr);
        if (boat != null)
        {
            boat.SetOff();
        }
        else { throw new ArgumentException("Boat is not in repo"); }
    }

    public void ReturnBoat(string sailNr)
    {
        Boat boat = _boats.FirstOrDefault(x => x.SailNumber == sailNr);
        if (boat != null)
        {
            boat.ReturnToBay();
        }
        else { throw new ArgumentException("Boat is not in repo"); }
    }

    public override string ToString()
    {
        return string.Join("\r\n", _boats);
    }

}

