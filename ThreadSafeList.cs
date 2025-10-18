using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;


public class ThreadSafeList<T> : IList<T>
{
    readonly Lazy<ReaderWriterLockSlim> _locker = new Lazy<ReaderWriterLockSlim>(() => new ReaderWriterLockSlim());
    readonly List<T> _innerList = new List<T>();

    ReaderWriterLockSlim Locker
    {
        get { return _locker.Value; }
    }

    public int IndexOf(T item)
    {
        this.Locker.EnterReadLock();
        try
        {
            return _innerList.IndexOf(item);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public void Insert(int index, T item)
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerList.Insert(index, item);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public void RemoveAt(int index)
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerList.RemoveAt(index);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public T this[int index]
    {
        get
        {
            this.Locker.EnterReadLock();
            try
            {
                return _innerList[index];
            }
            finally
            {
                this.Locker.ExitReadLock();
            }
        }
        set
        {
            this.Locker.EnterWriteLock();
            try
            {
                _innerList[index] = value;
            }
            finally
            {
                this.Locker.ExitWriteLock();
            }
        }
    }

    public void Add(T item)
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerList.Add(item);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public void AddRange(IEnumerable<T> collection)
    {
        if (collection == null)
            throw new ArgumentNullException(nameof(collection));

        this.Locker.EnterWriteLock();
        try
        {
            _innerList.AddRange(collection);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public void Clear()
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerList.Clear();
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public bool Contains(T item)
    {
        this.Locker.EnterReadLock();
        try
        {
            return _innerList.Contains(item);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public void CopyTo(T[] array, int arrayIndex)
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerList.CopyTo(array, arrayIndex);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public int Count
    {
        get
        {
            this.Locker.EnterReadLock();
            try
            {
                return _innerList.Count;
            }
            finally
            {
                this.Locker.ExitReadLock();
            }
        }
    }

    public bool IsReadOnly
    {
        get
        {
            this.Locker.EnterReadLock();
            try
            {
                return ((ICollection<T>)_innerList).IsReadOnly;
            }
            finally
            {
                this.Locker.ExitReadLock();
            }
        }
    }

    public bool Remove(T item)
    {
        this.Locker.EnterWriteLock();
        try
        {
            return _innerList.Remove(item);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public int RemoveAll(Predicate<T> match)
    {
        if (match == null)
            throw new ArgumentNullException(nameof(match));

        this.Locker.EnterWriteLock();
        try
        {
            return _innerList.RemoveAll(match);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public void RemoveRange(int index, int count)
    {
        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        this.Locker.EnterWriteLock();
        try
        {
            _innerList.RemoveRange(index, count);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public int FindIndex(Predicate<T> match)
    {
        if (match == null)
            throw new ArgumentNullException(nameof(match));

        this.Locker.EnterReadLock();
        try
        {
            return _innerList.FindIndex(match);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public int FindIndex(int startIndex, Predicate<T> match)
    {
        if (match == null)
            throw new ArgumentNullException(nameof(match));
        if (startIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(startIndex));

        this.Locker.EnterReadLock();
        try
        {
            return _innerList.FindIndex(startIndex, match);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public int FindIndex(int startIndex, int count, Predicate<T> match)
    {
        if (match == null)
            throw new ArgumentNullException(nameof(match));
        if (startIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(startIndex));
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        this.Locker.EnterReadLock();
        try
        {
            return _innerList.FindIndex(startIndex, count, match);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public void Sort()
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerList.Sort();
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public void Sort(IComparer<T> comparer)
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerList.Sort(comparer);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public void Sort(Comparison<T> comparison)
    {
        if (comparison == null)
            throw new ArgumentNullException(nameof(comparison));

        this.Locker.EnterWriteLock();
        try
        {
            _innerList.Sort(comparison);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public (List<T> True, List<T> False) Split(Func<T, bool> predicate)
    {
        if (predicate == null)
            throw new ArgumentNullException(nameof(predicate));

        var trueList = new List<T>();
        var falseList = new List<T>();

        this.Locker.EnterReadLock();
        try
        {
            foreach (var item in _innerList)
            {
                if (predicate(item))
                    trueList.Add(item);
                else
                    falseList.Add(item);
            }
        }
        finally
        {
            this.Locker.ExitReadLock();
        }

        return (trueList, falseList);
    }

    public IEnumerator<T> GetEnumerator()
    {
        this.Locker.EnterReadLock();
        try
        {
            foreach (var item in _innerList)
                yield return item;
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        this.Locker.EnterReadLock();
        try
        {
            foreach (var item in _innerList)
                yield return item;
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }
}