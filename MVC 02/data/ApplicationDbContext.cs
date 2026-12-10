
    using MVC_02.Models;
    using Microsoft.EntityFrameworkCore;
    using MVC_02.Models;
    using System.Reflection.Emit;
    using static System.Collections.Specialized.BitVector32;

    namespace MVC_02.data
    {
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }

            public DbSet<Member> Members => Set<Member>();

            public DbSet<Trainer> Trainers => Set<Trainer>();

            public DbSet<Plan> Plans => Set<Plan>();

            public DbSet<Session> Sessions => Set<Session>();

            public DbSet<Membership> Memberships => Set<Membership>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Member>(entity =>
                {
                    entity.Property(m => m.Name)
                        .HasMaxLength(50)
                        .IsRequired();

                    entity.Property(m => m.Email)
                        .HasMaxLength(100)
                        .IsRequired();

                    entity.HasIndex(m => m.Email).IsUnique();

                    entity.Property(m => m.Phone)
                        .HasMaxLength(11)
                        .IsRequired();

                    entity.HasIndex(m => m.Phone).IsUnique();

                    entity.Property(m => m.JoinDate)
                        .HasDefaultValueSql("GETDATE()");

                    entity.OwnsOne(m => m.Address);
                });

                modelBuilder.Entity<Trainer>(entity =>
                {
                    entity.Property(t => t.Name)
                        .HasMaxLength(50)
                        .IsRequired();

                    entity.Property(t => t.Email)
                        .HasMaxLength(100)
                        .IsRequired();

                    entity.HasIndex(t => t.Email).IsUnique();

                    entity.Property(t => t.Phone)
                        .HasMaxLength(11)
                        .IsRequired();

                    entity.HasIndex(t => t.Phone).IsUnique();

                    entity.Property(t => t.HireDate)
                        .HasDefaultValueSql("GETDATE()");

                    entity.Property(t => t.Speciality)
                        .IsRequired()
                        .HasMaxLength(100);

                    entity.OwnsOne(t => t.Address);
                });

                modelBuilder.Entity<Plan>(entity =>
                {
                    entity.Property(p => p.Name)
                        .HasMaxLength(100)
                        .IsRequired();

                    entity.Property(p => p.Price)
                        .HasPrecision(10, 2);

                    entity.ToTable(table =>
                    {
                        table.HasCheckConstraint(
                            "CK_Plan_DurationDays",
                            "[DurationDays] BETWEEN 1 AND 365");

                        table.HasCheckConstraint(
                            "CK_Plan_Price",
                            "[Price] >= 0");
                    });
                });

                modelBuilder.Entity<Session>(entity =>
                {
                    entity.Property(s => s.Description)
                        .IsRequired()
                        .HasMaxLength(500);

                    entity.ToTable(table =>
                    {
                        table.HasCheckConstraint(
                            "CK_Session_Capacity",
                            "[Capacity] BETWEEN 1 AND 25");

                        table.HasCheckConstraint(
                            "CK_Session_Dates",
                            "[EndDate] > [StartDate]");
                    });

                    entity.HasOne(s => s.Trainer)
                        .WithMany(t => t.Sessions)
                        .HasForeignKey(s => s.TrainerId)
                        .OnDelete(DeleteBehavior.Restrict);
                });

                modelBuilder.Entity<Membership>(entity =>
                {
                    entity.Property(m => m.StartDate)
                        .HasDefaultValueSql("GETDATE()");

                    entity.HasOne(m => m.Member)
                        .WithMany(m => m.Memberships)
                        .HasForeignKey(m => m.MemberId);

                    entity.HasOne(m => m.Plan)
                        .WithMany(p => p.Memberships)
                        .HasForeignKey(m => m.PlanId);
                });
            }
        }
    }