using MessagePack;
using Microsoft.Extensions.Options;

namespace EFCoreSecondLevelCacheInterceptor;

/// <summary>
///     High-Level API of MessagePack for C#.
/// </summary>
public class EFMessagePackSerializer : IEFDataSerializer
{
    private static readonly MessagePackFormatterFactory CustomFormatters = MessagePackFormatterFactory.Combine(
        new EFMessagePackDBNullFormatterFactory(),
        MessagePackFormatterFactory.DotNetOptimized
            .WithContractless(allowPrivate: true)
#pragma warning disable CS0618 // Preserve the v3 typeless behavior for trusted cache data.
            .WithTypeless(TypelessTypeLoader.LoadAnyType()));
#pragma warning restore CS0618
	
    private readonly bool _enableCompression;

    /// <summary>
    ///     High-Level API of MessagePack for C#.
    /// </summary>
    public EFMessagePackSerializer(IOptions<EFCoreSecondLevelCacheSettings> cacheSettings)
    {
        var options = cacheSettings.Value.AdditionalData as EFRedisCacheConfigurationOptions ??
                      throw new InvalidOperationException(
                          message: "Please call the UseStackExchangeRedisCacheProvider() method.");

        _enableCompression = options.EnableCompression;
    }

    private MessagePackSerializerOptions EfMessagePackSerializerOptions => field ??= GetSerializerOptions();

    /// <summary>
    ///     Serializes a given value with the specified buffer writer.
    /// </summary>
    /// <param name="obj"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public byte[] Serialize<T>(T? obj) => MessagePackSerializer.Serialize(obj, EfMessagePackSerializerOptions);

    /// <summary>
    ///     Deserializes a value of a given type from a sequence of bytes.
    /// </summary>
    /// <param name="data"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T? Deserialize<T>(byte[]? data)
        => data is null ? default : MessagePackSerializer.Deserialize<T>(data, EfMessagePackSerializerOptions);

    private MessagePackSerializerOptions GetSerializerOptions()
        => _enableCompression
            ? new MessagePackSerializerOptions(CustomFormatters).WithLz4BlockArray()
            : new MessagePackSerializerOptions(CustomFormatters);
}