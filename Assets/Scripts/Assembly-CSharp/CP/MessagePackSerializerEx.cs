using MessagePack;
using MessagePack.Formatters;

namespace CP
{
	public static class MessagePackSerializerEx
	{
		public static int Serialize<T>(T obj, byte[] buffer, int offset = 0)
		{
			return Serialize(obj, global::MessagePack.MessagePackSerializer.DefaultResolver, buffer, offset);
		}

		public static int Serialize<T>(T obj, global::MessagePack.IFormatterResolver resolver, byte[] buffer, int offset = 0)
		{
			global::MessagePack.Formatters.IMessagePackFormatter<T> formatterWithVerify = resolver.GetFormatterWithVerify<T>();
			byte[] bytes = buffer;
			return formatterWithVerify.Serialize(ref bytes, offset, obj, resolver);
		}
	}
}
