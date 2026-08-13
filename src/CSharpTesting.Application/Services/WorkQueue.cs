namespace CSharpTesting.Application.Services;

public sealed class NotificationService
{
    private readonly WorkQueue _queue;

    public NotificationService(WorkQueue queue)
    {
        _queue = queue;
    }

    public void Submit(string message) => _queue.Submit(message);

    public IReadOnlyList<string> Drain(int max) => _queue.Drain(max);
}

/// <summary>
/// Shared mutable state is always accessed under a lock (Concurrency Analysis PASS).
/// </summary>
public sealed class WorkQueue
{
    private readonly Queue<string> _pending = new();
    private int _processed;
    private readonly object _gate = new();

    public void Submit(string message)
    {
        lock (_gate)
        {
            _pending.Enqueue(message);
        }
    }

    public IReadOnlyList<string> Drain(int max)
    {
        lock (_gate)
        {
            var take = Math.Max(max, 0);
            var output = new List<string>();
            while (output.Count < take && _pending.Count > 0)
            {
                output.Add(_pending.Dequeue());
            }

            _processed += output.Count;
            return output;
        }
    }

    public int ProcessedCount
    {
        get
        {
            lock (_gate)
            {
                return _processed;
            }
        }
    }
}
