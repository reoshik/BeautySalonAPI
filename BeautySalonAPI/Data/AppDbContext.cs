using BeautySalonAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace BeautySalonAPI.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
 public DbSet<Client> Clients => Set<Client>();
 public DbSet<Master> Masters => Set<Master>();
 public DbSet<Service> Services => Set<Service>();
 public DbSet<Appointment> Appointments => Set<Appointment>();
 protected override void OnModelCreating(ModelBuilder b)
 {
  base.OnModelCreating(b);
  b.Entity<Appointment>().HasOne(a => a.Client).WithMany(x => x.Appointments).HasForeignKey(a => a.ClientId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Appointment>().HasOne(a => a.Master).WithMany(x => x.Appointments).HasForeignKey(a => a.MasterId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Appointment>().HasOne(a => a.Service).WithMany(x => x.Appointments).HasForeignKey(a => a.ServiceId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Client>().HasData(
   new Client { Id = 1, Name = "Анна", Phone = "0000000001" },
   new Client { Id = 2, Name = "Мария", Phone = "0000000002" },
   new Client { Id = 3, Name = "Елена", Phone = "0000000003" },
   new Client { Id = 4, Name = "Ольга", Phone = "0000000004" },
   new Client { Id = 5, Name = "Ирина", Phone = "0000000005" });
  b.Entity<Master>().HasData(
   new Master { Id = 1, Name = "Алина", Specialty = "Парикмахер" },
   new Master { Id = 2, Name = "Вера", Specialty = "Маникюр" },
   new Master { Id = 3, Name = "Дарья", Specialty = "Брови" },
   new Master { Id = 4, Name = "София", Specialty = "Визаж" },
   new Master { Id = 5, Name = "Нина", Specialty = "Педикюр" });
  b.Entity<Service>().HasData(
   new Service { Id = 1, Name = "Стрижка", Price = 1200m, DurationMinutes = 60 },
   new Service { Id = 2, Name = "Маникюр", Price = 1500m, DurationMinutes = 90 },
   new Service { Id = 3, Name = "Коррекция бровей", Price = 700m, DurationMinutes = 30 },
   new Service { Id = 4, Name = "Макияж", Price = 2000m, DurationMinutes = 60 },
   new Service { Id = 5, Name = "Педикюр", Price = 1800m, DurationMinutes = 90 });
  b.Entity<Appointment>().HasData(
   new Appointment { Id = 1, ClientId = 1, MasterId = 1, ServiceId = 1, Date = new DateTime(2026, 12, 20, 10, 0, 0) },
   new Appointment { Id = 2, ClientId = 2, MasterId = 2, ServiceId = 2, Date = new DateTime(2026, 12, 20, 11, 0, 0) },
   new Appointment { Id = 3, ClientId = 3, MasterId = 3, ServiceId = 3, Date = new DateTime(2026, 12, 20, 12, 0, 0) },
   new Appointment { Id = 4, ClientId = 4, MasterId = 4, ServiceId = 4, Date = new DateTime(2026, 12, 20, 13, 0, 0) },
   new Appointment { Id = 5, ClientId = 5, MasterId = 5, ServiceId = 5, Date = new DateTime(2026, 12, 20, 14, 0, 0) });
 }
}
