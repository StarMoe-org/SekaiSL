using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserColorfulPassFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserColorfulPass>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserColorfulPassFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "colorfulPassId", 0 },
				{ "receiveDays", 1 },
				{ "receivedAt", 2 },
				{ "expiredAt", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorfulPassId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("receiveDays"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("receivedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("expiredAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserColorfulPass value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.colorfulPassId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.receiveDays);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.receivedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.expiredAt);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserColorfulPass Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserColorfulPass userColorfulPass;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userColorfulPass = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int colorfulPassId;
				int receiveDays;
				ulong receivedAt;
				ulong expiredAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					colorfulPassId = 0;
					receiveDays = 0;
					receivedAt = 0uL;
					expiredAt = 0uL;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								expiredAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num4 + num3, out readSize);
								break;
							case 2:
								receivedAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num4 + num3, out readSize);
								break;
							case 1:
								receiveDays = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								colorfulPassId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					colorfulPassId = 0;
					receiveDays = 0;
					receivedAt = 0uL;
					expiredAt = 0uL;
				}
				readSize = num6 - offset;
				userColorfulPass = new global::Sekai.UserColorfulPass();
				userColorfulPass.colorfulPassId = colorfulPassId;
				userColorfulPass.receiveDays = receiveDays;
				userColorfulPass.receivedAt = receivedAt;
				userColorfulPass.expiredAt = expiredAt;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userColorfulPass).OnAfterDeserialize();
			}
			return userColorfulPass;
		}
	}
}
