using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Domain.Models
{
    public class Role:BaseEntity
    {
        public string RoleName { get; set; } = string.Empty;


        //UserRole rel
        //one user has mult task assgn
        public ICollection<UserRole>? UserRoles { get; set; }
    }
}
