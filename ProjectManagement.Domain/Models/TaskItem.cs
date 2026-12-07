using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public string Status { get; set; } = string.Empty;


        //Ownership
        public Guid CreatorId { get; set; }

        public User? Creator { get; set; }


        //Project relation
        public Guid ProjectId { get; set; }

        public Project? Project { get; set; }


        //task assgn rel
        public ICollection<TaskAssignment>? Assignments { get; set; }


        //comments rela
        public ICollection<Comment>? Comments { get; set; }
    }
}
