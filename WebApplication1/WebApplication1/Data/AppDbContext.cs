using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Block> Blocks { get; set; }
        public DbSet<Floor> Floors { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Cleaner> Cleaners { get; set; }
        public DbSet<FaultCategory> FaultCategories { get; set; }
        public DbSet<Fault> Faults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Block
            modelBuilder.Entity<Block>()
                .HasMany(b => b.Floors)
                .WithOne(f => f.Block)
                .HasForeignKey(f => f.BlockId);

            modelBuilder.Entity<Block>()
                .HasMany(b => b.Cleaners)
                .WithOne(c => c.AssignedBlock)
                .HasForeignKey(c => c.AssignedBlockId);

            // Floor
            modelBuilder.Entity<Floor>()
                .HasMany(f => f.Rooms)
                .WithOne(r => r.Floor)
                .HasForeignKey(r => r.FloorId);

            // Room
            modelBuilder.Entity<Room>()
                .HasMany(r => r.Students)
                .WithOne(s => s.Room)
                .HasForeignKey(s => s.RoomId);

            // User - Student (one-to-one)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Student)
                .WithOne(s => s.User)
                .HasForeignKey<Student>(s => s.UserId);

            // User - Cleaner (one-to-one)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Cleaner)
                .WithOne(c => c.User)
                .HasForeignKey<Cleaner>(c => c.UserId);

            // Student - Faults
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Faults)
                .WithOne(f => f.Student)
                .HasForeignKey(f => f.StudentId);

            // FaultCategory - Faults
            modelBuilder.Entity<FaultCategory>()
                .HasMany(fc => fc.Faults)
                .WithOne(f => f.FaultCategory)
                .HasForeignKey(f => f.CategoryId);

            // User username unique constraint
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // User-Student unique constraint
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.UserId)
                .IsUnique();

            // User-Cleaner unique constraint
            modelBuilder.Entity<Cleaner>()
                .HasIndex(c => c.UserId)
                .IsUnique();
        }
    }
}