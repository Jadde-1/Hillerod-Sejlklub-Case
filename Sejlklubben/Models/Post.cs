using System;
using System.Collections.Generic;
using System.Text;

namespace Sejlklubben.Models
{
    public class Post
    {
        private int _id;
        private string _header;
        private Member _member;
        private string _text;
        private DateTime _postdate;

        public Post(int id, string header, string text, DateTime postdate, Member member)
        {
            _id = id;
            _header = header;
            _member = member;
            _text = text;
            _postdate = postdate;
        }

        public int Id => _id;
        public string Header => _header;
        public string Text => _text;
        public DateTime PostDate => _postdate;
        public Member Member => _member;

        public override string ToString()
        {
            return $"Id: {_id}, Header: {_header}, Post Date: {_postdate}, Member: {_member}";
        }
    }
}
