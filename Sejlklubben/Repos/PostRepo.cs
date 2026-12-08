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
            if (post == null)
            {
                throw new ArgumentNullException(
                    nameof(post),
                    "Post må ikke være null");
            }

            _posts.Add(post);
        }
        public void RemovePost(int id)
        {
            Post post = GetById(id);

            if (post == null)
            {
                throw new InvalidOperationException(
                    $"Post med ID {id} findes ikke");
            }

            _posts.Remove(post);
        }
        public List<Post> GetAll()
        {
            return _posts.ToList();
        }
        public Post GetById(int id)
        {
            Post post = _posts.FirstOrDefault(post => post.Id == id);

            if (post == null)
            {
                throw new InvalidOperationException(
                    $"Post med ID {id} findes ikke");
            }

            return post;
        }
        public override string ToString()
        {
            return string.Join("\r\n", _posts);
        }
    }
}



