using Microsoft.EntityFrameworkCore;
using Notesbin.Models;

namespace Notesbin.Data
{
    public class NotesDbContext : DbContext
    {
        public NotesDbContext(DbContextOptions<NotesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Note>(entity =>
            {
                entity.ToTable("notes");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id");

                entity.Property(e => e.Title)
                    .HasColumnName("title")
                    .IsRequired();

                entity.Property(e => e.Body)
                    .HasColumnName("body")
                    .IsRequired();

                entity.Property(e => e.StartAt)
                    .HasColumnName("start_at")
                    .IsRequired();

                entity.Property(e => e.EndAt)
                    .HasColumnName("end_at");
            });
        }
    }
}
