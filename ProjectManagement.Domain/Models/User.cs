using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class User
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string UserEmail { get; set; } = string.Empty;


        //one user creates mult projs
        public ICollection<Project> Projects { get; set; } = null!;


        //one user creates mult tasks
        public ICollection<TaskItem> TaskItems { get; set; } = null!;


        //one user creates mult comms
        public ICollection<Comment> Comments { get; set; } = null!;


        //ProjectMember rel
        public ICollection<ProjectMember> ProjectMembers { get; set; } = null!;


        //one user has mult task assgn
        public ICollection<TaskAssignment> Assignments { get; set; } = null!;
    }
}
