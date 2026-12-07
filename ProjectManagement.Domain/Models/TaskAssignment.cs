using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class TaskAssignment
    {
        public Guid UserId { get; set; }

        public User User { get; set; } = null!;

        public Guid TaskItemId { get; set; }

        public TaskItem TaskItem { get; set; } = null!;

        public DateTime JoinedOn { get; set; }
    }
}
