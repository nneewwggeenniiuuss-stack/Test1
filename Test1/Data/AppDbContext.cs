using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using Test1.Entities;
using Test1.Enums;

namespace Test1.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Journal> Journals { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<UserTypeRequest> UserTypeRequests { get; set; }
        public DbSet<Questionaire> Questionaires { get; set; }
        public DbSet<DailyGoals> DailyGoals { get; set; }
        public DbSet<DailyLog> DailyLogs { get; set; }
        public DbSet<UserCommentLike> UserCommentLikes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            const string adminRoleId = "a18be9c0-aa65-4af8-bd17-00bd9344e575";
            const string userRoleId = "a68be9c0-aa65-4af8-bd17-00bd9344e575";
            const string adminUserId = "a18be9c0-aa65-4af8-bd17-00bd9344e576";

            const string adminRoleConcurrencyStamp = "f0270369-0951-4565-8859-6950cd6d05f3";
            const string userRoleConcurrencyStamp = "2a816752-1f48-434a-958e-128a8a25df93";
            const string adminUserConcurrencyStamp = "e512b988-c667-4d6a-8451-9f37c376c243";
            const string adminUserSecurityStamp = "f0653600-482a-464a-8f81-294713a242a4";

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = adminRoleConcurrencyStamp
                },
                new IdentityRole
                {
                    Id = userRoleId,
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = userRoleConcurrencyStamp
                }
            );

            var adminUser = new AppUser
            {
                Id = adminUserId,
                UserName = "admin@example.com",
                NormalizedUserName = "ADMIN@EXAMPLE.COM",
                Email = "admin@example.com",
                NormalizedEmail = "ADMIN@EXAMPLE.COM",
                EmailConfirmed = true,
                FullName = "Administrator",
                UserType = UserTypeEnum.User,
                SecurityStamp = adminUserSecurityStamp,
                ConcurrencyStamp = adminUserConcurrencyStamp
            };

            // Pre-hashed password for "Admin123!"
            const string adminPasswordHash = "AQAAAAIAAYagAAAAEL4bbTi/l7JskW67NK426nVQ32LyU6YUOm5j3HTyvLMADPHVYv4ehg3qQ7RJ9stGJQ==";

            adminUser.PasswordHash = adminPasswordHash;

            builder.Entity<AppUser>().HasData(adminUser);

            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = adminRoleId,
                    UserId = adminUserId
                }
            );
        }
    }
}