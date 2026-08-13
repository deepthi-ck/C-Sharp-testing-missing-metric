namespace CSharpTesting.Infrastructure.Caching;

public sealed class ReportCache
{
    private const int Capacity = 64;
    private readonly Dictionary<string, int> _values = new();
    private readonly LinkedList<string> _order = new();
    private readonly object _gate = new();

    public void Put(string key, int value)
    {
        lock (_gate)
        {
            if (_values.ContainsKey(key))
            {
                _order.Remove(key);
            }

            _values[key] = value;
            _order.AddLast(key);
            while (_values.Count > Capacity)
            {
                var oldest = _order.First!.Value;
                _order.RemoveFirst();
                _values.Remove(oldest);
            }
        }
    }

    public int? Get(string key)
    {
        lock (_gate)
        {
            return _values.TryGetValue(key, out var value) ? value : null;
        }
    }

    public int Size
    {
        get
        {
            lock (_gate)
            {
                return _values.Count;
            }
        }
    }
}
