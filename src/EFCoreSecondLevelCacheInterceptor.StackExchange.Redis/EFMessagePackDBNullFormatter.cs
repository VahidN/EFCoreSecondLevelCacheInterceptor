using MessagePack;

namespace EFCoreSecondLevelCacheInterceptor;

/// <summary>
///     The contract for serialization of some specific type.
/// </summary>
public sealed partial class EFMessagePackDBNullFormatter<TWriteBuffer, TReadBuffer>
    : IMessagePackFormatter<TWriteBuffer, TReadBuffer, DBNull?>
{
    /// <inheritdoc />
    public void Initialize(MessagePackFormatterResolver resolver)
    {
    }
	
    /// <inheritdoc />
    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, DBNull? value)
        => buffer.WriteNil();
		
    /// <inheritdoc />
    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref DBNull? value)
    {
        value = buffer.TryReadNil()
            ? DBNull.Value
            : throw new MessagePackSerializationException("Expected nil for DBNull.");    
    }
}