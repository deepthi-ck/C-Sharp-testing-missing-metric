namespace CSharpTesting.Performance.Concurrency;

public sealed class AsyncReportRunner
{
    public Task<int> SummarizeAsync(int[] values, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var total = 0;
            foreach (var value in values)
            {
                total += value;
            }

            return total;
        }, cancellationToken);
    }
}
