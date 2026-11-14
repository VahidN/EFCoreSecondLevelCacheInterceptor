using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EFCoreSecondLevelCacheInterceptor;

/// <summary>
///     Entity Framework Core Second Level Caching Library
/// </summary>
/// <remarks>
///     Entity Framework Core Second Level Caching Library
///     Please use
///     services.AddDbContextPool&lt;ApplicationDbContext&gt;((serviceProvider, optionsBuilder) =&gt;
///     optionsBuilder.UseSqlServer(...).AddInterceptors(serviceProvider.GetRequiredService&lt;SecondLevelCacheInterceptor
///     &gt;()));
///     to register it.
/// </remarks>
public class SecondLevelCacheInterceptor(
    IDbCommandInterceptorProcessor processor) : DbCommandInterceptor
{
    /// <summary>
    ///     Called immediately after EF calls System.Data.Common.DbCommand.ExecuteNonQuery
    /// </summary>
    public override int NonQueryExecuted(DbCommand command, CommandExecutedEventData eventData, int result)
        => processor.ProcessExecutedCommands(command, eventData?.Context, result);

    /// <summary>
    ///     Called immediately after EF calls System.Data.Common.DbCommand.ExecuteNonQueryAsync.
    /// </summary>
    public override ValueTask<int> NonQueryExecutedAsync(DbCommand command, CommandExecutedEventData eventData,
        int result, CancellationToken cancellationToken = default)
    {
        var processExecutedCommandsAsync = processor.ProcessExecutedCommandsAsync(command, eventData?.Context, result,
            cancellationToken);

        return new ValueTask<int>(processExecutedCommandsAsync);
    }

    /// <summary>
    ///     Called just before EF intends to call System.Data.Common.DbCommand.ExecuteNonQuery.
    /// </summary>
    public override InterceptionResult<int> NonQueryExecuting(DbCommand command, CommandEventData eventData,
        InterceptionResult<int> result)
        => processor.ProcessExecutingCommands(command, eventData?.Context, result);

    /// <summary>
    ///     Called just before EF intends to call System.Data.Common.DbCommand.ExecuteNonQueryAsync.
    /// </summary>
    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command,
        CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        var processExecutingCommandsAsync = processor.ProcessExecutingCommandsAsync(command, eventData?.Context, result,
            cancellationToken);

        return new ValueTask<InterceptionResult<int>>(processExecutingCommandsAsync);
    }

    /// <summary>
    ///     Called immediately after EF calls System.Data.Common.DbCommand.ExecuteReader.
    /// </summary>
    public override DbDataReader ReaderExecuted(DbCommand command, CommandExecutedEventData eventData,
        DbDataReader result)
        => processor.ProcessExecutedCommands(command, eventData?.Context, result);

    /// <summary>
    ///     Called immediately after EF calls System.Data.Common.DbCommand.ExecuteReaderAsync.
    /// </summary>
    public override ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData eventData,
        DbDataReader result, CancellationToken cancellationToken = default)
    {
        var processExecutedCommands = processor.ProcessExecutedCommandsAsync(command, eventData?.Context, result,
            cancellationToken);

        return new ValueTask<DbDataReader>(processExecutedCommands);
    }

    /// <summary>
    ///     Called just before EF intends to call System.Data.Common.DbCommand.ExecuteReader.
    /// </summary>
    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
        => processor.ProcessExecutingCommands(command, eventData?.Context, result);

    /// <summary>
    ///     Called just before EF intends to call System.Data.Common.DbCommand.ExecuteReaderAsync.
    /// </summary>
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
        CommandEventData eventData, InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        var processExecutingCommandsAsync = processor.ProcessExecutingCommandsAsync(command, eventData?.Context, result,
            cancellationToken);

        return new ValueTask<InterceptionResult<DbDataReader>>(processExecutingCommandsAsync);
    }

    /// <summary>
    ///     Called immediately after EF calls System.Data.Common.DbCommand.ExecuteScalar.
    /// </summary>
    public override object? ScalarExecuted(DbCommand command, CommandExecutedEventData eventData, object? result)
        => processor.ProcessExecutedCommands(command, eventData?.Context, result);

    /// <summary>
    ///     Called immediately after EF calls System.Data.Common.DbCommand.ExecuteScalarAsync.
    /// </summary>
    public override ValueTask<object?> ScalarExecutedAsync(DbCommand command, CommandExecutedEventData eventData,
        object? result, CancellationToken cancellationToken = default)
    {
        var processExecutedCommandsAsync = processor.ProcessExecutedCommandsAsync(command, eventData?.Context, result,
            cancellationToken);

        return new ValueTask<object?>(processExecutedCommandsAsync);
    }

    /// <summary>
    ///     Called just before EF intends to call System.Data.Common.DbCommand.ExecuteScalar.
    /// </summary>
    public override InterceptionResult<object> ScalarExecuting(DbCommand command, CommandEventData eventData,
        InterceptionResult<object> result)
        => processor.ProcessExecutingCommands(command, eventData?.Context, result);

    /// <summary>
    ///     Called just before EF intends to call System.Data.Common.DbCommand.ExecuteScalarAsync.
    /// </summary>
    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(DbCommand command,
        CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default)
    {
        var processExecutingCommandsAsync = processor.ProcessExecutingCommandsAsync(command, eventData?.Context, result,
            cancellationToken);

        return new ValueTask<InterceptionResult<object>>(processExecutingCommandsAsync);
    }
}