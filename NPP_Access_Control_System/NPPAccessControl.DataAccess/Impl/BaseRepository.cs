using Microsoft.EntityFrameworkCore;
using NPPAccessControl.DataAccess.Repositories.Interfaces;

namespace NPPAccessControl.DataAccess.Repositories.Impl;

public abstract class BaseRepository<T> : IRepository<T>
    where T : class
{
    private readonly DbSet<T> _set;
    private readonly DbContext _context;

    protected BaseRepository(DbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public IEnumerable<T> GetAll()
    {
        return _set.ToList();
    }

    public T? Get(int id)
    {
        return _set.Find(id);
    }

    public IEnumerable<T> Find(Func<T, bool> predicate)
    {
        return _set.Where(predicate).ToList();
    }

    public void Create(T item)
    {
        _set.Add(item);
    }

    public void Update(T item)
    {
        _context.Entry(item).State = EntityState.Modified;
    }

    public void Delete(int id)
    {
        var item = Get(id);

        if (item != null)
        {
            _set.Remove(item);
        }
    }
}