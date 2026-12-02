using System;
using System.Collections.Generic;
using System.Text;

namespace Sejlklubben.Models;

public class Repair
{
    private static int _number;
    private int _id;
    private string _description;
    private bool _isFixed;
    private DateTime _discovered;

    public Repair(string description)
    {
        _number++;
        _id = _number;
        _description = description;
        _isFixed = false;
        _discovered = DateTime.Now;
    }

    public int Id { get { return _id; } }
    public string Description { get { return _description; } }
    public bool IsFixed { get { return _isFixed; } }
    public DateTime Discovered { get { return _discovered; } }

    public void Fixed()
    {
        _isFixed = true;
    }

    public override string ToString()
    {
        return $"Repair ID: {_id}, Description of repair: {_description}, Fixed status: {_isFixed}, Discovered at: {_discovered}";
    }
}
