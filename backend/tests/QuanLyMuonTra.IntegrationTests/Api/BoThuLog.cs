using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace QuanLyMuonTra.IntegrationTests.Api;

public sealed class BoThuLog : ILoggerProvider
{
    private readonly ConcurrentQueue<string> _dsDong = new();

    public IReadOnlyCollection<string> DsDong => _dsDong.ToArray();

    public ILogger CreateLogger(string categoryName) => new NhatKy(categoryName, _dsDong);

    public void Dispose()
    {
    }

    private sealed class NhatKy(string danhMuc, ConcurrentQueue<string> dsDong) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            var dong = $"{danhMuc} [{logLevel}] {formatter(state, exception)}";
            if (exception is not null)
            {
                dong += Environment.NewLine + exception;
            }

            dsDong.Enqueue(dong);
        }
    }
}

