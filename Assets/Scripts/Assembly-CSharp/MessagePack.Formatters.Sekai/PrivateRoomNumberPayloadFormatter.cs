using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class PrivateRoomNumberPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PrivateRoomNumberPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PrivateRoomNumberPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "privateRoomType", 0 },
				{ "roomNo", 1 },
				{ "roomId", 2 },
				{ "createdAt", 3 },
				{ "multiLiveLobbyId", 4 },
				{ "liveRuleType", 5 },
				{ "parameter", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("privateRoomType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("roomNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("roomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("createdAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiLiveLobbyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveRuleType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("parameter")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PrivateRoomNumberPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.privateRoomType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.roomNo);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.roomId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.createdAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.multiLiveLobbyId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.liveRuleType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.parameter, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.PrivateRoomNumberPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.PrivateRoomNumberPayload privateRoomNumberPayload;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				privateRoomNumberPayload = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string parameter;
				string liveRuleType;
				int? multiLiveLobbyId;
				long createdAt;
				string roomId;
				int roomNo;
				string privateRoomType;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					parameter = null;
					liveRuleType = null;
					multiLiveLobbyId = null;
					createdAt = 0L;
					roomId = null;
					roomNo = 0;
					privateRoomType = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								parameter = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								liveRuleType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								multiLiveLobbyId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								createdAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 2:
								roomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								roomNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								privateRoomType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					parameter = null;
					liveRuleType = null;
					multiLiveLobbyId = null;
					createdAt = 0L;
					roomId = null;
					roomNo = 0;
					privateRoomType = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				privateRoomNumberPayload = new global::Sekai.PrivateRoomNumberPayload();
				privateRoomNumberPayload.privateRoomType = privateRoomType;
				privateRoomNumberPayload.roomNo = roomNo;
				privateRoomNumberPayload.roomId = roomId;
				privateRoomNumberPayload.createdAt = createdAt;
				privateRoomNumberPayload.multiLiveLobbyId = multiLiveLobbyId;
				privateRoomNumberPayload.liveRuleType = liveRuleType;
				privateRoomNumberPayload.parameter = parameter;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)privateRoomNumberPayload).OnAfterDeserialize();
			}
			return privateRoomNumberPayload;
		}
	}
}
