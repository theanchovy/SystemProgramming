using System;
using System.Threading;
using System.Threading.Tasks;

namespace HomeWork2._1.Model;

public class Calculate
{
    private CancellationTokenSource? _cancellationTokenSource;

    public async Task<long> CalculateEvenSumWithThreadPoolAsync(long rangeEnd)
    {
        _cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = _cancellationTokenSource.Token;

        int numThreads = Environment.ProcessorCount;
        long rangePerThread = rangeEnd / numThreads;
        var tasks = new Task<long>[numThreads];

        for (int i = 0; i < numThreads; i++)
        {
            long start = i * rangePerThread + 1;
            long end = (i == numThreads - 1) ? rangeEnd : (i + 1) * rangePerThread;

            tasks[i] = Task.Run(() =>
            {
                try
                {
                    return CalculatePartialSum(start, end, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    // Перехватываем отмену внутри задачи — возвращаем 0
                    return 0;
                }
            }, cancellationToken);
        }

        try
        {
            var results = await Task.WhenAll(tasks);
            long totalSum = 0;
            foreach (var partialSum in results)
            {
                checked { totalSum += partialSum; }
            }
            return totalSum;
        }
        catch (OperationCanceledException)
        {
            // Если отмена произошла на уровне Task.WhenAll
            return 0;
        }
    }

    private long CalculatePartialSum(long start, long end, CancellationToken cancellationToken)
    {
        long partialSum = 0;
        for (long j = start; j <= end; j++)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                // Вместо ThrowIfCancellationRequested() — просто прерываем цикл
                return 0;
            }

            if (j % 2 == 0)
            {
                partialSum += j;
            }
        }
        return partialSum;
    }

    public void CancelCalculation()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = null;
    }
}

