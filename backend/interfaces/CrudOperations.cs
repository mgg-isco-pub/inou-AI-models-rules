public abstract class CrudOperations<T>
{
    public abstract void Add(T item);
    public abstract T? Find(object id);
    public abstract List<T> List();
    public abstract void Update(T item);
    public abstract void Delete(T item);
}