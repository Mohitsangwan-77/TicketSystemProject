using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Models;


namespace TicketSystem.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public virtual DbSet<Categories> Categories { get; set; }

        public virtual DbSet<TicketComments> TicketComments { get; set; }

        public virtual DbSet<TicketStatusHistory> TicketStatusHistory { get; set; }

        public virtual DbSet<Tickets> Tickets { get; set; }

        public virtual DbSet<ApplicationUser> AspNetUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categories>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__CATEGORI__3214EC07437F58B4");

                entity.ToTable("CATEGORIES");

                entity.HasIndex(e => e.Name, "UQ__CATEGORI__737584F6419A4C5A").IsUnique();

                entity.Property(e => e.Name).HasMaxLength(100);
            });

            modelBuilder.Entity<TicketComments>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__TicketCo__3214EC0702092966");

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.CreatedByUserId).HasMaxLength(450);

                entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TicketComments)
                    .HasForeignKey(d => d.CreatedByUserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TicketComments_Users");
            });

            modelBuilder.Entity<TicketStatusHistory>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__TicketSt__3214EC07C1DA68E8");

                entity.Property(e => e.ChangeAt).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.ChangeByUserId).HasMaxLength(450);

                entity.HasOne(d => d.ChangeByUser).WithMany(p => p.TicketStatusHistory)
                    .HasForeignKey(d => d.ChangeByUserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TicketStatusHistory_Users");

                entity.HasOne(d => d.Ticket).WithMany(p => p.TicketStatusHistory)
                    .HasForeignKey(d => d.TicketId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TicketStatusHistory_Tickets");
            });

            modelBuilder.Entity<Tickets>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Tickets__3214EC07FD2FB8E9");

                entity.HasIndex(e => e.TicketNo, "UQ__Tickets__712CCE6549BD56CA").IsUnique();

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.Description).HasMaxLength(100);
                entity.Property(e => e.Priority).HasMaxLength(50);
                entity.Property(e => e.Status).HasMaxLength(70);
                entity.Property(e => e.TicketNo).HasMaxLength(50);
                entity.Property(e => e.Title).HasMaxLength(50);
            });

            base.OnModelCreating(modelBuilder);
        }
    }

}
