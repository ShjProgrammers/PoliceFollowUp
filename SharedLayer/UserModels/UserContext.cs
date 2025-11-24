using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace SharedLayer.UserModels
{
    public class UserContext : DbContext
    {
        public UserContext() : base("name=dbconnectionString")
        {
        }

        // DbSets for each table
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Systems> SystemModels { get; set; }
        public DbSet<UserPermission> UsersPermissions { get; set; }
        public DbSet<LoginLog> LoginLogs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Map table names explicitly (if you want control)
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>().ToTable("roles");
            modelBuilder.Entity<Systems>().ToTable("systems");
            modelBuilder.Entity<UserPermission>().ToTable("UsersPermission");
            modelBuilder.Entity<LoginLog>().ToTable("login_logs");

            // Configure relationships (optional, EF handles most automatically)
            modelBuilder.Entity<UserPermission>()
                .HasRequired(up => up.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(up => up.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UserPermission>()
                .HasRequired(up => up.Role)
                .WithMany(r => r.UserPermissions)
                .HasForeignKey(up => up.RoleId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UserPermission>()
                .HasRequired(up => up.SystemModel)
                .WithMany(s => s.UserPermissions)
                .HasForeignKey(up => up.SystemId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LoginLog>()
                .HasOptional(ll => ll.User)
                .WithMany(u => u.LoginLogs)
                .HasForeignKey(ll => ll.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LoginLog>()
                .HasOptional(ll => ll.SystemModel)
                .WithMany(s => s.LoginLogs)
                .HasForeignKey(ll => ll.SystemId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
