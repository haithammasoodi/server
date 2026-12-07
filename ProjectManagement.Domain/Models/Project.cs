using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class Project
    {
        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; } = string.Empty;

        public string ProjectDescription { get; set; } = string.Empty;


        //nav
        //Ownership
        public Guid CreatorId { get; set; }

        public User Creator { get; set; } = null!;


        //one proj mult tasks
        public ICollection<TaskItem> TaskItems { get; set; } = null!;


        //ProjectMember rel
        public ICollection<ProjectMember> ProjectMembers { get; set; } = null!;
    }
}
