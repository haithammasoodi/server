using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class ProjectMember
    {
        public Guid UserId { get; set; }

        public User? User { get; set; }

        public Guid ProjectId { get; set; }

        public Project? Project { get; set; }

        public string Role { get; set; } = string.Empty;

        public DateTime JoinedOn { get; set; } = DateTime.UtcNow;
    }
}
