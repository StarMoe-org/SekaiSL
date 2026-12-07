using MessagePack;

namespace CP
{
	public class BinarySerializer
	{
		public static byte[] Serialize<T>(T data)
		{
			return global::MessagePack.MessagePackSerializer.Serialize(data);
		}

		public static int Serialize<T>(ref byte[] buffer, T data)
		{
			return global::MessagePack.MessagePackSerializer.Serialize(ref buffer, data);
		}

		public static T Deserialize<T>(byte[] bytes)
		{
			return global::MessagePack.MessagePackSerializer.Deserialize<T>(bytes);
		}
	}
}
