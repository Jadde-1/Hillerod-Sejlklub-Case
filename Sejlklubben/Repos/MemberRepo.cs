using System;
using System.Collections.Generic;
using System.Text;
using Sejlklubben.Models;

namespace Sejlklubben.Repos;

public class MemberRepo
{
    private List<Member> _members = new List<Member>();

    public void AddNewMember(Member member)
    {
        _members.Add(member);
    }

    public void RemoveMember(int id)
    {
        // For-loop neede since foreach cant handel the power of removal while running.
        for (int i = 0; i < _members.Count; i++)
        {
            if (_members[i].GetId == id)
            {
                _members.RemoveAt(i);
                break;
            }
        }
    }

    public List<Member> GetAll()
    {
        return _members;
    }

    public Member GetById(int id)
    {
        return _members[id];
    }

    public override string ToString()
    {
        string memberString = "";
        foreach (Member member in _members)
        {
            String.Join(member.ToString()+"\n\r", memberString);
        }
        return memberString;
    }
}

