using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class DebugUserCustomProfileObtainAllRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.DebugUserCustomProfileObtainAllRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugUserCustomProfileObtainAllRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "quantity", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("quantity") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.DebugUserCustomProfileObtainAllRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num2 + (num + offset), value.quantity);
		}

		public global::Sekai.ApiData.DebugUserCustomProfileObtainAllRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.DebugUserCustomProfileObtainAllRequest debugUserCustomProfileObtainAllRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugUserCustomProfileObtainAllRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int quantity;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					quantity = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value))
						{
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							if (value == 0)
							{
								quantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								num5 = readSize;
								goto IL_0180;
							}
						}
						num5 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3));
						IL_0180:
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					quantity = 0;
				}
				readSize = num6 - offset;
				debugUserCustomProfileObtainAllRequest = new global::Sekai.ApiData.DebugUserCustomProfileObtainAllRequest();
				debugUserCustomProfileObtainAllRequest.quantity = quantity;
			}
			return debugUserCustomProfileObtainAllRequest;
		}
	}
}
