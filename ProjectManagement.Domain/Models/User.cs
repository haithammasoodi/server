using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class User : BaseEntity
    {
        public string UserName { get; set; } = string.Empty;

        public string UserEmail { get; set; } = string.Empty;

        public string HashedPassword { get; set; } = string.Empty;


        //one user creates mult projs
        public ICollection<Project>? Projects { get; set; }


        //one user creates mult tasks
        public ICollection<TaskItem>? TaskItems { get; set; }


        //one user creates mult comms
        public ICollection<Comment>? Comments { get; set; }


        //ProjectMember rel
        public ICollection<ProjectMember>? ProjectMembers { get; set; }


        //one user has mult task assgn
        public ICollection<TaskAssignment>? Assignments { get; set; }


        //one user has mult roles
        public ICollection<UserRole>? UserRoles { get; set; }
    }
}
