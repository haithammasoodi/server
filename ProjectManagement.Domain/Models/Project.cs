using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class Project : BaseEntity
    {
        public string ProjectName { get; set; } = string.Empty;

        public string ProjectDescription { get; set; } = string.Empty;


        //nav
        //Ownership
        public Guid CreatorId { get; set; }

        public User? Creator { get; set; }


        //one proj mult tasks
        public ICollection<TaskItem>? TaskItems { get; set; }


        //ProjectMember rel
        public ICollection<ProjectMember>? ProjectMembers { get; set; }
    }
}
