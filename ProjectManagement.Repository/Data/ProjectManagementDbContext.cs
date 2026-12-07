using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Repository.Data
{
    public class ProjectManagementDbContext : DbContext
    {
        public ProjectManagementDbContext( DbContextOptions<ProjectManagementDbContext> options ) : base( options )
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<TaskItem> Items { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<ProjectMember> Members { get; set; }
        public DbSet<TaskAssignment> Assignments { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        //Fluent API
        protected override void OnModelCreating( ModelBuilder modelBuilder )
        {
            base.OnModelCreating( modelBuilder );

            //user
            modelBuilder.Entity<User>( entity =>
            {
                entity.HasKey( u => u.Id );

                entity.Property( u => u.UserName )
                      .IsRequired()
                      .HasMaxLength( 100 );

                entity.Property( u => u.UserEmail )
                      .IsRequired()
                      .HasMaxLength( 150 );
            } );

            //project
            modelBuilder.Entity<Project>( entity =>
            {
                entity.HasKey( u => u.Id );

                entity.Property( u => u.ProjectName )
                      .IsRequired()
                      .HasMaxLength( 200 );

                entity.Property( u => u.ProjectDescription )
                      .IsRequired()
                      .HasMaxLength( 1000 );

                //Creater relationship (User -> Projects)
                entity.HasOne( p => p.Creator )
                      .WithMany( u => u.Projects )
                      .HasForeignKey( p => p.CreatorId )
                      .OnDelete( DeleteBehavior.Restrict );
            } );

            //taskItem
            modelBuilder.Entity<TaskItem>( entity =>
            {
                entity.HasKey( t => t.Id );

                entity.Property( t => t.Title )
                      .IsRequired()
                      .HasMaxLength( 200 );

                entity.Property( t => t.Status )
                      .HasMaxLength( 50 );

                // Relationship (Project-TaskItems)
                entity.HasOne( t => t.Project )
                      .WithMany( p => p.TaskItems )
                      .HasForeignKey( t => t.ProjectId )
                      .OnDelete( DeleteBehavior.Cascade );

                // Creator relation (User -> Tasks)
                entity.HasOne( t => t.Creator )
                      .WithMany( u => u.TaskItems )
                      .HasForeignKey( t => t.CreatorId )
                      .OnDelete( DeleteBehavior.Restrict );
            } );

            //comment
            modelBuilder.Entity<Comment>( entity =>
            {
                entity.HasKey( c => c.Id );

                entity.Property( c => c.Content )
                      .IsRequired()
                      .HasMaxLength( 1000 );

                // Relationship (Comment - Task)
                entity.HasOne( c => c.TaskItem )
                      .WithMany( t => t.Comments )
                      .HasForeignKey( c => c.TaskId )
                      .OnDelete( DeleteBehavior.Cascade );

                // User relationship
                entity.HasOne( c => c.User )
                      .WithMany( u => u.Comments )
                      .HasForeignKey( c => c.UserId )
                      .OnDelete( DeleteBehavior.Restrict );
            } );

            //projectMember
            modelBuilder.Entity<ProjectMember>( entity =>
            {
                entity.HasKey( pm => new { pm.UserId, pm.ProjectId } );

                entity.Property( pm => pm.Role )
                      .IsRequired()
                      .HasMaxLength( 50 );

                entity.HasOne( pm => pm.User )
                      .WithMany( u => u.ProjectMembers )
                      .HasForeignKey( pm => pm.UserId )
                      .OnDelete( DeleteBehavior.Cascade );

                entity.HasOne( pm => pm.Project )
                      .WithMany( p => p.ProjectMembers )
                      .HasForeignKey( pm => pm.ProjectId )
                      .OnDelete( DeleteBehavior.Cascade );
            } );

            //taskAssignment
            modelBuilder.Entity<TaskAssignment>( entity =>
            {
                entity.HasKey( ta => new { ta.UserId, ta.TaskItemId } );

                entity.HasOne( ta => ta.User )
                      .WithMany( u => u.Assignments )
                      .HasForeignKey( ta => ta.UserId )
                      .OnDelete( DeleteBehavior.Cascade );

                entity.HasOne( ta => ta.TaskItem )
                      .WithMany( t => t.Assignments )
                      .HasForeignKey( ta => ta.TaskItemId )
                      .OnDelete( DeleteBehavior.Cascade );
            } );

            //role
            modelBuilder.Entity<Role>( entity =>
            {
                entity.HasKey( r => r.Id );

                entity.Property( r => r.RoleName )
                      .IsRequired()
                      .HasMaxLength( 100 );
            } );

            //userRole
            modelBuilder.Entity<UserRole>( entity =>
            {
                entity.HasKey( ur => new { ur.UserId, ur.RoleId } );

                entity.HasOne( ur => ur.User )
                      .WithMany( u => u.UserRoles )
                      .HasForeignKey( ur => ur.UserId )
                      .OnDelete( DeleteBehavior.Cascade );

                entity.HasOne( ur => ur.Role )
                      .WithMany( r => r.UserRoles )
                      .HasForeignKey( ur => ur.RoleId )
                      .OnDelete( DeleteBehavior.Cascade );
            } );
        }
    }
}
