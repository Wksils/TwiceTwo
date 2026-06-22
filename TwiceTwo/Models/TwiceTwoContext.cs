using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TwiceTwo.Models;

public partial class TwiceTwoContext : DbContext
{
    public TwiceTwoContext()
    {
        Database.EnsureCreated();
    }

    public TwiceTwoContext(DbContextOptions<TwiceTwoContext> options)
        : base(options)
    {
        Database.EnsureCreated();
    }

    public virtual DbSet<Activity> Activities { get; set; }

    public virtual DbSet<Interest> Interests { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=TwiceTwo;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(e => e.ActivityId).HasName("PK__Activiti__482FBD63A057AA00");

            entity.Property(e => e.ActivityId).HasColumnName("activity_id");
            entity.Property(e => e.About).HasColumnName("about");
            entity.Property(e => e.AgeRestriction).HasColumnName("age_restriction");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(1000)
                .HasColumnName("image_url");
            entity.Property(e => e.Location)
                .HasMaxLength(500)
                .HasColumnName("location");
            entity.Property(e => e.MaxParticipants).HasColumnName("max_participants");
            entity.Property(e => e.OrganizerId).HasColumnName("organizer_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");

            entity.HasOne(d => d.Organizer).WithMany(p => p.Activities)
                .HasForeignKey(d => d.OrganizerId)
                .HasConstraintName("FK__Activitie__organ__5BE2A6F2");

            entity.HasMany(d => d.Interests).WithMany(p => p.Activities)
                .UsingEntity<Dictionary<string, object>>(
                    "ActivityInterest",
                    r => r.HasOne<Interest>().WithMany()
                        .HasForeignKey("InterestId")
                        .HasConstraintName("FK__ActivityI__inter__5FB337D6"),
                    l => l.HasOne<Activity>().WithMany()
                        .HasForeignKey("ActivityId")
                        .HasConstraintName("FK__ActivityI__activ__5EBF139D"),
                    j =>
                    {
                        j.HasKey("ActivityId", "InterestId").HasName("PK__Activity__88DA1C99A57F45F1");
                        j.ToTable("ActivityInterests");
                        j.IndexerProperty<int>("ActivityId").HasColumnName("activity_id");
                        j.IndexerProperty<int>("InterestId").HasColumnName("interest_id");
                    });
        });

        modelBuilder.Entity<Interest>(entity =>
        {
            entity.HasKey(e => e.InterestId).HasName("PK__Interest__0F5A1FAD6F2CC7BB");

            entity.HasIndex(e => e.Name, "UQ__Interest__72E12F1BCF24C7B9").IsUnique();

            entity.Property(e => e.InterestId).HasColumnName("interest_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__B9BE370FA6E0E138");

            entity.HasIndex(e => e.Email, "UQ__Users__AB6E61646F8C19ED").IsUnique();

            entity.HasIndex(e => e.Username, "UQ__Users__F3DBC572B31167E7").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasColumnName("gender");
            entity.Property(e => e.HasSubscription).HasColumnName("has_subscription");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("phone_number");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");

            entity.HasMany(d => d.Interests).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserInterest",
                    r => r.HasOne<Interest>().WithMany()
                        .HasForeignKey("InterestId")
                        .HasConstraintName("FK__UserInter__inter__5629CD9C"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("FK__UserInter__user___5535A963"),
                    j =>
                    {
                        j.HasKey("UserId", "InterestId").HasName("PK__UserInte__794B96F53836AAA3");
                        j.ToTable("UserInterests");
                        j.IndexerProperty<int>("UserId").HasColumnName("user_id");
                        j.IndexerProperty<int>("InterestId").HasColumnName("interest_id");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
