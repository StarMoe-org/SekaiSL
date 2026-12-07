using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UpdateExpResultFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UpdateExpResult>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UpdateExpResultFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "beforeTotalExp", 0 },
				{ "afterTotalExp", 1 },
				{ "beforeExp", 2 },
				{ "afterExp", 3 },
				{ "beforeLevel", 4 },
				{ "afterLevel", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeTotalExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterTotalExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterLevel")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UpdateExpResult value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeTotalExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterTotalExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterLevel);
		}

		public global::Sekai.UpdateExpResult Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UpdateExpResult updateExpResult;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				updateExpResult = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int beforeTotalExp;
				int afterTotalExp;
				int beforeExp;
				int afterExp;
				int beforeLevel;
				int afterLevel;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					beforeTotalExp = 0;
					afterTotalExp = 0;
					beforeExp = 0;
					afterExp = 0;
					beforeLevel = 0;
					afterLevel = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								afterLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								beforeLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								afterExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								beforeExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								afterTotalExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								beforeTotalExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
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
					beforeTotalExp = 0;
					afterTotalExp = 0;
					beforeExp = 0;
					afterExp = 0;
					beforeLevel = 0;
					afterLevel = 0;
				}
				readSize = num6 - offset;
				updateExpResult = new global::Sekai.UpdateExpResult();
				updateExpResult.beforeTotalExp = beforeTotalExp;
				updateExpResult.afterTotalExp = afterTotalExp;
				updateExpResult.beforeExp = beforeExp;
				updateExpResult.afterExp = afterExp;
				updateExpResult.beforeLevel = beforeLevel;
				updateExpResult.afterLevel = afterLevel;
			}
			return updateExpResult;
		}
	}
}
