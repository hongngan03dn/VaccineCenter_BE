using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vaccine.Domain.Entities;

namespace Vaccine.Infrastructure.Data
{
    public partial class VaccineDbContext : DbContext
    {
        public VaccineDbContext()
        {
        }

        public VaccineDbContext(DbContextOptions<VaccineDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<OffShift> OffShifts { get; set; }
        public virtual DbSet<Domain.Entities.Vaccine> Vaccines { get; set; }
        public virtual DbSet<MedicalRecord> MedicalRecords { get; set; }
        public virtual DbSet<VaccineHistory> VaccineHistorys { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<ChatSession> ChatSessions { get; set; }
        public virtual DbSet<ChatMessage> ChatMessages { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.IdRole);

                entity.ToTable("Role");

                entity.Property(e => e.IdRole).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.IdUser);

                entity.ToTable("User");

                entity.Property(e => e.IdUser).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

                entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users).HasForeignKey(d => d.IdRole);
            });

            modelBuilder.Entity<OffShift>(entity =>
            {
                entity.HasKey(e => e.IdOffShift);

                entity.ToTable("OffShift");

                entity.Property(e => e.IdOffShift).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
                entity.Property(e => e.OffDate).HasColumnType("datetime");

                entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.OffShifts).HasForeignKey(d => d.IdUser);
            });

            modelBuilder.Entity<Domain.Entities.Vaccine>(entity =>
            {
                entity.HasKey(e => e.IdVaccine);

                entity.ToTable("Vaccine");

                entity.Property(e => e.IdVaccine).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MedicalRecord>(entity =>
            {
                entity.HasKey(e => e.IdMedicalRecord);

                entity.ToTable("MedicalRecord");

                entity.Property(e => e.IdMedicalRecord).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
                entity.Property(e => e.DOB).HasColumnType("datetime");

                entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.MedicalRecords).HasForeignKey(d => d.IdUser);
            });

            modelBuilder.Entity<VaccineHistory>(entity =>
            {
                entity.HasKey(e => e.IdVaccineHistory);

                entity.ToTable("VaccineHistory");

                entity.Property(e => e.IdVaccineHistory).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
                entity.Property(e => e.VaccinationDate).HasColumnType("datetime");

                entity.HasOne(d => d.IdMedicalRecordNavigation).WithMany(p => p.VaccineHistorys).HasForeignKey(d => d.IdMedicalRecord);
                entity.HasOne(d => d.IdVaccineNavigation).WithMany(p => p.VaccineHistorys).HasForeignKey(d => d.IdVaccine);
            });

            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(e => e.IdAppointment);

                entity.ToTable("Appointment");

                entity.Property(e => e.IdAppointment).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
                entity.Property(e => e.AppointmentDate).HasColumnType("datetime");

                entity.HasOne(d => d.IdPatientNavigation).WithMany(p => p.AppointmentsIdPatientNavigation).HasForeignKey(d => d.IdPatient);
                entity.HasOne(d => d.IdDoctorNavigation).WithMany(p => p.AppointmentsIdDoctorNavigation).HasForeignKey(d => d.IdDoctor);
                entity.HasOne(d => d.IdVaccineNavigation).WithMany(p => p.Appointments).HasForeignKey(d => d.IdVaccine);
            });

            modelBuilder.Entity<ChatSession>(entity =>
            {
                entity.HasKey(e => e.IdChatSession);

                entity.ToTable("ChatSession");

                entity.Property(e => e.IdChatSession).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

                entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.ChatSessions).HasForeignKey(d => d.IdUser);
            });

            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(e => e.IdChatMessage);

                entity.ToTable("ChatMessage");

                entity.Property(e => e.IdChatMessage).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

                entity.HasOne(d => d.IdChatSessionNavigation).WithMany(p => p.ChatMessages).HasForeignKey(d => d.IdChatSession);
            });

            OnModelCreatingPartial(modelBuilder);
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
