using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBankPR.Models
{
    public partial class BloodBankDbContext : DbContext
    {
        public BloodBankDbContext()
        {
        }

        public BloodBankDbContext(DbContextOptions<BloodBankDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<BloodBankLoactions> BloodBankLoactions { get; set; }
        public virtual DbSet<BloodType> BloodType { get; set; }
        public virtual DbSet<BloodUnits> BloodUnits { get; set; }
        public virtual DbSet<BloodUnitsRequests> BloodUnitsRequests { get; set; }
        public virtual DbSet<Donation> Donation { get; set; }
        public virtual DbSet<DonationRequest> DonationRequest { get; set; }
        public virtual DbSet<Login> Login { get; set; }
        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<UserType> UserType { get; set; }
        public virtual DbSet<Verification> Verification { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=mssql001.use1.my-hosting-panel.com;Database=dragons3_bloodbanks;User ID=dragons3_admin;Password=Z3160@jase;Integrated Security=False;Trusted_Connection=False; TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BloodBankLoactions>(entity =>
            {
                entity.Property(e => e.Address)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.ResponsableUser)
                    .WithMany(p => p.BloodBankLoactions)
                    .HasForeignKey(d => d.ResponsableUserId)
                    .HasConstraintName("FK_BloodBankLoactions_User");
            });

            modelBuilder.Entity<BloodType>(entity =>
            {
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<BloodUnits>(entity =>
            {
                entity.Property(e => e.LastUnitsInDate)
                    .HasColumnName("lastUnitsInDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastUnitsOutDate)
                    .HasColumnName("lastUnitsOutDate")
                    .HasColumnType("datetime");

                entity.HasOne(d => d.BloodType)
                    .WithMany(p => p.BloodUnits)
                    .HasForeignKey(d => d.BloodTypeId)
                    .HasConstraintName("FK_BloodUnits_BloodTypeId");
            });

            modelBuilder.Entity<BloodUnitsRequests>(entity =>
            {
                entity.Property(e => e.ApprovedAt).HasColumnType("datetime");

                entity.Property(e => e.DateTime).HasColumnType("datetime");

                entity.Property(e => e.DoctorNote)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.DonationRequiredAt).HasColumnType("date");

                entity.HasOne(d => d.BloodType)
                    .WithMany(p => p.BloodUnitsRequests)
                    .HasForeignKey(d => d.BloodTypeId)
                    .HasConstraintName("FK_BloodUnitsRequests_BloodType");

                entity.HasOne(d => d.TheNereastBloodBank)
                    .WithMany(p => p.BloodUnitsRequests)
                    .HasForeignKey(d => d.TheNereastBloodBankId)
                    .HasConstraintName("FK_BloodUnitsRequests_BloodBankLoactions");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.BloodUnitsRequests)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_BloodUnitsRequests_User");
            });

            modelBuilder.Entity<Donation>(entity =>
            {
                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.HasOne(d => d.ApprovedByNavigation)
                    .WithMany(p => p.DonationApprovedByNavigation)
                    .HasForeignKey(d => d.ApprovedBy)
                    .HasConstraintName("FK_Donation_User1");

                entity.HasOne(d => d.DonationRequest)
                    .WithMany(p => p.Donation)
                    .HasForeignKey(d => d.DonationRequestId)
                    .HasConstraintName("FK_Donation_DonationRequest");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.DonationUser)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Donation_User");
            });

            modelBuilder.Entity<DonationRequest>(entity =>
            {
                entity.Property(e => e.DateTime).HasColumnType("datetime");

                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.DonationStartAt).HasColumnType("datetime");

                entity.Property(e => e.DontationEndAt).HasColumnType("datetime");

                entity.Property(e => e.Title)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.RequiredBloodType)
                    .WithMany(p => p.DonationRequest)
                    .HasForeignKey(d => d.RequiredBloodTypeId)
                    .HasConstraintName("FK_DonationRequest_BloodTypeId");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.DonationRequest)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_DonationRequest_User");
            });

            modelBuilder.Entity<Login>(entity =>
            {
                entity.Property(e => e.LastLogin)
                    .HasColumnName("lastLogin")
                    .HasColumnType("datetime");

                entity.Property(e => e.Lastlogout)
                    .HasColumnName("lastlogout")
                    .HasColumnType("datetime");

                entity.Property(e => e.Password)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Username)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Login)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Login_User");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Address)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.BirthDate).HasColumnType("date");

                entity.Property(e => e.Email)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.HasOne(d => d.BloodType)
                    .WithMany(p => p.User)
                    .HasForeignKey(d => d.BloodTypeId)
                    .HasConstraintName("FK_User_BloodTypeId");

                entity.HasOne(d => d.UserType)
                    .WithMany(p => p.User)
                    .HasForeignKey(d => d.UserTypeId)
                    .HasConstraintName("FK_User_UserType");
            });

            modelBuilder.Entity<UserType>(entity =>
            {
                entity.Property(e => e.TypeName)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Verification>(entity =>
            {
                entity.HasKey(e => e.VerificationCodeId)
                    .HasName("PK_Verificationm");

                entity.Property(e => e.Code)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.ExpireDate).HasColumnType("datetime");

                entity.Property(e => e.UserEmail).IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
