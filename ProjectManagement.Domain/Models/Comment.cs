using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class Comment
    {
        public Guid CommentId { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTime Created { get; set; }


        //Task relation
        public Guid TaskId { get; set; }

        public TaskItem TaskItem { get; set; } = null!;


        //User relation
        public Guid UserId { get; set; }

        public User User { get; set; } = null!;
    }
}
