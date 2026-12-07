using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Repository.Data
{
    public class ProjectManagementDbContext:DbContext
    {
        public ProjectManagementDbContext(DbContextOptions<ProjectManagementDbContext> options):base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<TaskItem> Items { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<ProjectMember> Members { get; set; }
        public DbSet<TaskAssignment> Assignments { get; set; }
    }
}
