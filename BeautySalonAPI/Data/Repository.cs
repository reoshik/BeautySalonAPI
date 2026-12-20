using Microsoft.EntityFrameworkCore;

namespace BeautySalonAPI.Data;

public interface IRepository<T> where T : class
{
    Task<List<T>> AllAsync();
    Task<T> GetAsync(int id);
    void Add(T item);
    void Remove(T item);
}

public class Repository<T>(AppDbContext db, IQueryable<T>? query = null) : IRepository<T>
    where T : class
{
    private readonly IQueryable<T> source = query ?? db.Set<T>();

    public Task<List<T>> AllAsync() => source.AsNoTracking()
        .OrderBy(x => EF.Property<int>(x, "Id")).ToListAsync();

    public async Task<T> GetAsync(int id) =>
        await source.SingleOrDefaultAsync(x => EF.Property<int>(x, "Id") == id)
        ?? throw new ApiException(404, $"Объект с ID {id} не найден.");

    public void Add(T item) => db.Set<T>().Add(item);
    public void Remove(T item) => db.Set<T>().Remove(item);
}
