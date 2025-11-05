using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sistema_de_Gestión_de_Hospital_API.Models;

namespace Sistema_de_Gestión_de_Hospital_API
{
    namespace Sistema_de_Gestión_de_Hospital_API
    {
        public class ApplicationdbContext : DbContext
        {
            public ApplicationdbContext(DbContextOptions<ApplicationdbContext> options)
                : base(options)
            {
            }

            public DbSet<Appointment> Appointments { get; set; }
            public DbSet<Department> Departments { get; set; }
            public DbSet<Patient> Patients { get; set; }
            public DbSet<Schedule> Schedules { get; set; }
            public DbSet<ScheduleDay> ScheduleDays { get; set; }
            public DbSet<State> States { get; set; }
            public DbSet<User> Users { get; set; }
            public DbSet<UserType> UserTypes { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
                    v => v.ToDateTime(TimeOnly.MinValue),
                    v => DateOnly.FromDateTime(v));

                modelBuilder.Entity<Appointment>()
                    .Property(a => a.AppointmentDate)
                    .HasConversion(dateOnlyConverter);

                modelBuilder.Entity<ScheduleDay>()
                    .Property(sd => sd.schuduleday)
                    .HasConversion(dateOnlyConverter);

                // User
                modelBuilder.Entity<User>()
                    .HasIndex(u => u.Email)
                    .IsUnique();

                // Appointment
                modelBuilder.Entity<Appointment>()
                    .HasOne(a => a.Patient)
                    .WithMany(p => p.appointments)
                    .HasForeignKey(a => a.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Appointment>()
                    .HasOne(a => a.Doctor)
                    .WithMany()
                    .HasForeignKey(a => a.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Appointment>()
                    .HasOne(a => a.State)
                    .WithMany()
                    .HasForeignKey(a => a.StateId)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Appointment>()
                    .HasOne(a => a.Department)
                    .WithMany()
                    .HasForeignKey(a => a.DepartmenId)
                    .OnDelete(DeleteBehavior.Restrict);
                // Appointment ↔ Schedule (muchos a muchos)
                modelBuilder.Entity<Appointment>()
                    .HasMany(a => a.schedules)
                    .WithMany() // si luego quieres filtrar por doctor, se puede extender
                    .UsingEntity<Dictionary<string, object>>(
                        "AppointmentSchedules",
                        j => j.HasOne<Schedule>().WithMany().HasForeignKey("ScheduleId"),
                        j => j.HasOne<Appointment>().WithMany().HasForeignKey("AppointmentId")
                    );


                // User relations
                modelBuilder.Entity<User>()
                    .HasOne(u => u.State)
                    .WithMany()
                    .HasForeignKey(u => u.StateId)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<User>()
                    .HasOne(u => u.UserType)
                    .WithMany()
                    .HasForeignKey(u => u.UserTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<User>()
                    .HasOne(u => u.Department)
                    .WithMany()
                    .HasForeignKey(u => u.DepartmenId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Patient
                modelBuilder.Entity<Patient>()
                    .HasOne(p => p.State)
                    .WithMany()
                    .HasForeignKey(p => p.StateId)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Patient>()
                    .HasMany(p => p.Doctors)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "PatientDoctors",
                        j => j.HasOne<User>().WithMany().HasForeignKey("DoctorId"),
                        j => j.HasOne<Patient>().WithMany().HasForeignKey("PatientId")
                    );

                // ScheduleDay
                modelBuilder.Entity<ScheduleDay>()
                    .HasOne(sd => sd.schedule)
                    .WithMany()
                    .HasForeignKey(sd => sd.ScheduleId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Lengths
                modelBuilder.Entity<User>(e =>
                {
                    e.Property(x => x.FirstName).HasMaxLength(100);
                    e.Property(x => x.LastName).HasMaxLength(100);
                    e.Property(x => x.Email).HasMaxLength(200);
                    e.Property(x => x.PhoneNumber).HasMaxLength(50);
                });

                modelBuilder.Entity<Patient>(e =>
                {
                    e.Property(x => x.FirstName).HasMaxLength(100);
                    e.Property(x => x.LastName).HasMaxLength(100);
                    e.Property(x => x.Identification).HasMaxLength(50);
                    e.Property(x => x.Gender).HasMaxLength(20);
                    e.Property(x => x.PhoneNumber).HasMaxLength(50);
                    e.Property(x => x.Email).HasMaxLength(200);
                });

                modelBuilder.Entity<State>(e =>
                {
                    e.Property(x => x.Name).HasMaxLength(100);
                });

                modelBuilder.Entity<UserType>(e =>
                {
                    e.Property(x => x.Name).HasMaxLength(100);
                });

                modelBuilder.Entity<Department>(e =>
                {
                    e.Property(x => x.Name).HasMaxLength(150);
                });

                modelBuilder.Entity<Schedule>(e =>
                {
                    e.Property(x => x.Time).HasMaxLength(50);
                });

                modelBuilder.Entity<Appointment>(e =>
                {
                    e.Property(x => x.Reason).HasMaxLength(250);
                    e.Property(x => x.Notes).HasMaxLength(1000);
                });

                // Schedules 30 min
                var schedules = new List<Schedule>();
                int id = 1;
                for (int hour = 0; hour < 24; hour++)
                {
                    schedules.Add(new Schedule { Id = id++, Time = $"{hour:00}:00" });
                    schedules.Add(new Schedule { Id = id++, Time = $"{hour:00}:30" });
                }
                modelBuilder.Entity<Schedule>().HasData(schedules);

                // Seed State
                modelBuilder.Entity<State>().HasData(
                    new State { Id = 1, Name = "Activo" },
                    new State { Id = 2, Name = "Inactivo" },
                    new State { Id = 3, Name = "Eliminado" }
                );

                // Seed UserType
                modelBuilder.Entity<UserType>().HasData(
                    new UserType { Id = 1, Name = "Administrador" },
                    new UserType { Id = 2, Name = "Doctor" },
                    new UserType { Id = 3, Name = "Paciente" },
                    new UserType { Id = 4, Name = "Recepcionista" },
                    new UserType { Id = 5, Name = "Enfermero" }
                );

                // ⬇⬇⬇ ARREGLO RÁPIDO
                modelBuilder.Entity<Patient>().Ignore("States");

                // =======================
                // SEED DATA PARA DEPARTMENTS
                // =======================
                modelBuilder.Entity<Department>().HasData(
                    new Department { Id = 1, Name = "Cardiología" },
                    new Department { Id = 2, Name = "Pediatría" },
                    new Department { Id = 3, Name = "Medicina General" },
                    new Department { Id = 4, Name = "Ginecología y Obstetricia" },
                    new Department { Id = 5, Name = "Dermatología" },
                    new Department { Id = 6, Name = "Neurología" },
                    new Department { Id = 7, Name = "Oftalmología" },
                    new Department { Id = 8, Name = "Otorrinolaringología" },
                    new Department { Id = 9, Name = "Traumatología" },
                    new Department { Id = 10, Name = "Radiología" },
                    new Department { Id = 11, Name = "Laboratorio Clínico" },
                    new Department { Id = 12, Name = "Urgencias" },
                    new Department { Id = 13, Name = "Farmacia" },
                    new Department { Id = 14, Name = "Administración" },
                    new Department { Id = 15, Name = "Soporte Técnico" }
                );
            }
        }
    }
}
