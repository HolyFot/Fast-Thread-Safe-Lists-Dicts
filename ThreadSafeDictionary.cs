using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

public class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>
{
    readonly Lazy<ReaderWriterLockSlim> _locker = new Lazy<ReaderWriterLockSlim>(() => new ReaderWriterLockSlim());
    readonly Dictionary<TKey, TValue> _innerDictionary = new Dictionary<TKey, TValue>();

    ReaderWriterLockSlim Locker
    {
        get { return _locker.Value; }
    }

    public void Add(TKey key, TValue value)
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerDictionary.Add(key, value);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public bool ContainsKey(TKey key)
    {
        this.Locker.EnterReadLock();
        try
        {
            return _innerDictionary.ContainsKey(key);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public bool ContainsValue(TValue value)
    {
        this.Locker.EnterReadLock();
        try
        {
            return _innerDictionary.ContainsValue(value);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public ICollection<TKey> Keys
    {
        get
        {
            this.Locker.EnterReadLock();
            try
            {
                return new List<TKey>(_innerDictionary.Keys);
            }
            finally
            {
                this.Locker.ExitReadLock();
            }
        }
    }

    public bool Remove(TKey key)
    {
        this.Locker.EnterWriteLock();
        try
        {
            return _innerDictionary.Remove(key);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        this.Locker.EnterReadLock();
        try
        {
            return _innerDictionary.TryGetValue(key, out value);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public ICollection<TValue> Values
    {
        get
        {
            this.Locker.EnterReadLock();
            try
            {
                return new List<TValue>(_innerDictionary.Values);
            }
            finally
            {
                this.Locker.ExitReadLock();
            }
        }
    }

    public TValue this[TKey key]
    {
        get
        {
            this.Locker.EnterReadLock();
            try
            {
                return _innerDictionary[key];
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
                _innerDictionary[key] = value;
            }
            finally
            {
                this.Locker.ExitWriteLock();
            }
        }
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        this.Locker.EnterWriteLock();
        try
        {
            _innerDictionary.Add(item.Key, item.Value);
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
            _innerDictionary.Clear();
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        this.Locker.EnterReadLock();
        try
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)_innerDictionary).Contains(item);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        this.Locker.EnterReadLock();
        try
        {
            ((ICollection<KeyValuePair<TKey, TValue>>)_innerDictionary).CopyTo(array, arrayIndex);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public int Count
    {
        get
        {
            this.Locker.EnterReadLock();
            try
            {
                return _innerDictionary.Count;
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
                return ((ICollection<KeyValuePair<TKey, TValue>>)_innerDictionary).IsReadOnly;
            }
            finally
            {
                this.Locker.ExitReadLock();
            }
        }
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        this.Locker.EnterWriteLock();
        try
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)_innerDictionary).Remove(item);
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        this.Locker.EnterReadLock();
        try
        {
            // Create a copy of the dictionary to enumerate
            var snapshot = new Dictionary<TKey, TValue>(_innerDictionary);
            return snapshot.GetEnumerator();
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    // Additional useful methods

    public void AddOrUpdate(TKey key, TValue addValue, Func<TKey, TValue, TValue> updateValueFactory)
    {
        this.Locker.EnterWriteLock();
        try
        {
            if (_innerDictionary.ContainsKey(key))
            {
                _innerDictionary[key] = updateValueFactory(key, _innerDictionary[key]);
            }
            else
            {
                _innerDictionary[key] = addValue;
            }
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public bool TryAdd(TKey key, TValue value)
    {
        this.Locker.EnterWriteLock();
        try
        {
            if (!_innerDictionary.ContainsKey(key))
            {
                _innerDictionary.Add(key, value);
                return true;
            }
            return false;
        }
        finally
        {
            this.Locker.ExitWriteLock();
        }
    }

    public TValue GetOrAdd(TKey key, TValue value)
    {
        this.Locker.EnterUpgradeableReadLock();
        try
        {
            if (_innerDictionary.TryGetValue(key, out TValue resultValue))
            {
                return resultValue;
            }

            this.Locker.EnterWriteLock();
            try
            {
                if (!_innerDictionary.TryGetValue(key, out resultValue))
                {
                    _innerDictionary[key] = value;
                    return value;
                }
                return resultValue;
            }
            finally
            {
                this.Locker.ExitWriteLock();
            }
        }
        finally
        {
            this.Locker.ExitUpgradeableReadLock();
        }
    }

    public ThreadSafeDictionary<TKey, TValue> SortByKeys(bool ascending = true)
    {
        this.Locker.EnterReadLock();
        try
        {
            var sortedDict = new ThreadSafeDictionary<TKey, TValue>();
            var sortedPairs = ascending
                ? _innerDictionary.OrderBy(x => x.Key)
                : _innerDictionary.OrderByDescending(x => x.Key);

            foreach (var pair in sortedPairs)
            {
                sortedDict.Add(pair.Key, pair.Value);
            }
            return sortedDict;
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public ThreadSafeDictionary<TKey, TValue> SortByValues(bool ascending = true)
    {
        this.Locker.EnterReadLock();
        try
        {
            var sortedDict = new ThreadSafeDictionary<TKey, TValue>();
            var sortedPairs = ascending
                ? _innerDictionary.OrderBy(x => x.Value)
                : _innerDictionary.OrderByDescending(x => x.Value);

            foreach (var pair in sortedPairs)
            {
                sortedDict.Add(pair.Key, pair.Value);
            }
            return sortedDict;
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public IEnumerable<ThreadSafeDictionary<TKey, TValue>> Split(int count)
    {
        if (count <= 0)
            throw new ArgumentException("Count must be greater than zero.", nameof(count));

        this.Locker.EnterReadLock();
        try
        {
            var itemCount = _innerDictionary.Count;
            if (itemCount == 0)
                return Enumerable.Empty<ThreadSafeDictionary<TKey, TValue>>();

            var itemsPerDictionary = (int)Math.Ceiling((double)itemCount / count);
            return SplitBySize(itemsPerDictionary);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public IEnumerable<ThreadSafeDictionary<TKey, TValue>> SplitBySize(int size)
    {
        if (size <= 0)
            throw new ArgumentException("Size must be greater than zero.", nameof(size));

        this.Locker.EnterReadLock();
        try
        {
            if (_innerDictionary.Count == 0)
                return Enumerable.Empty<ThreadSafeDictionary<TKey, TValue>>();

            return _innerDictionary
                .Select((kvp, index) => new { kvp, index })
                .GroupBy(x => x.index / size)
                .Select(g =>
                {
                    var newDict = new ThreadSafeDictionary<TKey, TValue>();
                    foreach (var item in g)
                    {
                        newDict.Add(item.kvp.Key, item.kvp.Value);
                    }
                    return newDict;
                })
                .ToList();
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }

    public SplitResult<TKey, TValue> SplitByPredicate(Func<KeyValuePair<TKey, TValue>, bool> predicate)
    {
        if (predicate == null)
            throw new ArgumentNullException(nameof(predicate));

        this.Locker.EnterReadLock();
        try
        {
            var matches = new ThreadSafeDictionary<TKey, TValue>();
            var nonMatches = new ThreadSafeDictionary<TKey, TValue>();

            foreach (var kvp in _innerDictionary)
            {
                if (predicate(kvp))
                {
                    matches.Add(kvp.Key, kvp.Value);
                }
                else
                {
                    nonMatches.Add(kvp.Key, kvp.Value);
                }
            }

            return new SplitResult<TKey, TValue>(matches, nonMatches);
        }
        finally
        {
            this.Locker.ExitReadLock();
        }
    }
}

public class SplitResult<K, V>
{
    public ThreadSafeDictionary<K, V> Matches { get; }
    public ThreadSafeDictionary<K, V> NonMatches { get; }

    public SplitResult(ThreadSafeDictionary<K, V> matches, ThreadSafeDictionary<K, V> nonMatches)
    {
        Matches = matches;
        NonMatches = nonMatches;
    }
}