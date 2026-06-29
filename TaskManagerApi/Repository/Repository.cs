using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagerApi.Repository;

public class Repository<T>
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public List<T> GetAll()
    {
        return new List<T>(_items);
    }

    public List<T> FindAll(Predicate<T> predicate)
    {
        return _items.FindAll(predicate);
    }
}
