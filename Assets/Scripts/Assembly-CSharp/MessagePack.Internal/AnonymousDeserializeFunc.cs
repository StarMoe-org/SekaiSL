namespace MessagePack.Internal
{
	internal delegate T AnonymousDeserializeFunc<T>(object[] customFormatters, byte[] bytes, int offset, global::MessagePack.IFormatterResolver resolver, out int readSize);
}
