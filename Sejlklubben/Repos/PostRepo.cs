using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Sejlklubben.Models;


namespace Sejlklubben.Models
{
    public class PostRepo
    {
        private List<Post> _posts = new List<Post>();

        public void AddNewPost(Post post)
        {
            _posts.Add(post);
        }

        public void RemovePost(int id)
        {
            Post post = GetById(id);

            if (post != null)
            {
                _posts.Remove(post);
            }
        }
        public List<Post> GetAll()
        {
            return _posts;
        }
        public Post GetById(int id)
        {
            return _posts.Find(post => post.Id == id);
        }
        public override string ToString()
        {
            return $"PostRepo contains {_posts.Count} posts";
        }
    }
}


