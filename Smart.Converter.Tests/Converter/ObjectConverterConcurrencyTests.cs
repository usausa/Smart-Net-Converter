namespace Smart.Converter;

using Smart.Converter.Converters;
using Smart.Converter.Types;

public sealed class ObjectConverterConcurrencyTests
{
    [Fact]
    public void ConvertConcurrentlyWithResetDoesNotBreak()
    {
        RunConcurrently(static c => c.Reset(), assertValue: true);
    }

    [Fact]
    public void ConvertConcurrentlyWithSetFactoriesDoesNotBreak()
    {
        RunConcurrently(static c => c.SetFactories(DefaultObjectFactories.Create()), assertValue: false);
    }

    [Fact]
    public async Task ConvertConcurrentlyWithSetFactoriesDoesNotKeepOldConverter()
    {
        const int workerCount = 4;
        const int iterations = 3_000;
        var converter = new ObjectConverter(CreateFactories(0));
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        var workers = Enumerable.Range(0, workerCount).Select(_ => Task.Run(
            () =>
            {
                while (!token.IsCancellationRequested)
                {
                    converter.Convert<ConstructorStructType?>("x");
                }
            },
            CancellationToken.None)).ToArray();

        var mismatch = 0;
        for (var i = 1; i <= iterations; i++)
        {
            converter.TryConvert("x", typeof(ConstructorStructType), out _);
            converter.SetFactories(CreateFactories(i));
            if (converter.Convert<ConstructorStructType?>("x")?.Value != i)
            {
                mismatch++;
            }
        }

        await cts.CancelAsync();
        await Task.WhenAll(workers);

        Assert.Equal(0, mismatch);
    }

    private static IEnumerable<IConverterFactory> CreateFactories(int value) =>
        [new ConstructorConverterFactory(), new CallbackConverterFactory(value, null)];

    private static void RunConcurrently(Action<ObjectConverter> mutate, bool assertValue)
    {
        var converter = new ObjectConverter(DefaultObjectFactories.Create());
        const int workerCount = 4;
        const int iterations = 20_000;
        using var workersDone = new CountdownEvent(workerCount);

        var workers = new Task[workerCount];
        for (var i = 0; i < workerCount; i++)
        {
            workers[i] = Task.Run(() =>
            {
                try
                {
                    for (var n = 0; n < iterations; n++)
                    {
                        var value = converter.Convert<int>("123");
                        if (assertValue && (value != 123))
                        {
                            throw new InvalidOperationException($"Unexpected value: {value}");
                        }

                        _ = converter.CanConvert(typeof(string), typeof(int));
                    }
                }
                finally
                {
                    // ReSharper disable once AccessToDisposedClosure
                    workersDone.Signal();
                }
            });
        }

        var mutator = Task.Run(() =>
        {
            // ReSharper disable once AccessToDisposedClosure
            while (!workersDone.IsSet)
            {
                mutate(converter);
                Thread.Yield();
            }
        });

        var all = workers.Append(mutator).ToArray();
        var completed = Task.WaitAll(all, TimeSpan.FromSeconds(30));

        Assert.True(completed, "Concurrent execution did not finish in time (possible deadlock).");
    }
}
