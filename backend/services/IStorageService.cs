using System.Collections.Generic;

public interface IStorageService<T> where T : class
{
    void Add(T item);
    T? Find(object id);
    List<T> List();
    void Update(T item);
    void Delete(T item);
}