using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class StorageService<T> : CrudOperations<T>, IStorageService<T> where T : class
{
    private readonly StorageDbContext _context;
    private readonly DbSet<T> _dbSet;

    public StorageService(StorageDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public StorageService() : this(new StorageDbContext())
    {
    }

    public override void Add(T item)
    {
        _dbSet.Add(item);
        _context.SaveChanges();
    }

    public override T? Find(object id)
    {
        return _dbSet.Find(id);
    }

    public override List<T> List()
    {
        return _dbSet.ToList();
    }

    public override void Update(T item)
    {
        _dbSet.Update(item);
        _context.SaveChanges();
    }

    public override void Delete(T item)
    {
        _dbSet.Remove(item);
        _context.SaveChanges();
    }
}