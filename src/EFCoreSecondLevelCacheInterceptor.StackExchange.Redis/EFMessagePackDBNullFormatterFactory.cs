using MessagePack;
namespace EFCoreSecondLevelCacheInterceptor;
/// <summary>
///     Creates formatters for <see cref="DBNull"/>.
/// </summary>
public sealed partial class EFMessagePackDBNullFormatterFactory : MessagePackFormatterFactory
{
    /// <inheritdoc />
    public override object? CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
        => type == typeof(DBNull) ? new EFMessagePackDBNullFormatter<TWriteBuffer, TReadBuffer>() : null;
}