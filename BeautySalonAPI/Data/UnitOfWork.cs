using BeautySalonAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonAPI.Data;

public interface IUnitOfWork
{
    IRepository<Client> Clients { get; }
    IRepository<Master> Masters { get; }
    IRepository<Service> Services { get; }
    IRepository<Appointment> Appointments { get; }
    Task CheckReferencesAsync(Appointment item);
    Task SaveAsync();
}

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public IRepository<Client> Clients { get; } = new Repository<Client>(db);
    public IRepository<Master> Masters { get; } = new Repository<Master>(db);
    public IRepository<Service> Services { get; } = new Repository<Service>(db);
    public IRepository<Appointment> Appointments { get; } = new Repository<Appointment>(db, db.Appointments.Include(x => x.Client).Include(x => x.Master).Include(x => x.Service));

    public async Task CheckReferencesAsync(Appointment item)
    {
        item.Client = await db.Clients.FindAsync(item.ClientId)
            ?? throw new ApiException(400, "Клиент не найден.");
        item.Master = await db.Masters.FindAsync(item.MasterId)
            ?? throw new ApiException(400, "Мастер не найден.");
        item.Service = await db.Services.FindAsync(item.ServiceId)
            ?? throw new ApiException(400, "Услуга не найдена.");
    }

    public Task SaveAsync() => db.SaveChangesAsync();
}
