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
        Member member = _members.FirstOrDefault(x => x.Id == id);

        if (member != null)
        {
            _members.Remove(member);
        } else
        {
            throw new ArgumentException("No member with that id");
        }
    }

    public List<Member> GetAll()
    {
        return _members.ToList();
    }

    public Member GetById(int id)
    {
        return _members[id];
    }

    public override string ToString()
    {
        return string.Join("\r\n", _members);
    }
}

