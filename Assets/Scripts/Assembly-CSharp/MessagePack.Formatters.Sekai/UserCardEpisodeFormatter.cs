using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserCardEpisodeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserCardEpisode>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCardEpisodeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "cardEpisodeId", 0 },
				{ "scenarioStatus", 1 },
				{ "scenarioStatusReasons", 2 },
				{ "isNotSkipped", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardEpisodeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scenarioStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scenarioStatusReasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isNotSkipped")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserCardEpisode value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardEpisodeId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scenarioStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.scenarioStatusReasons, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isNotSkipped);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserCardEpisode Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserCardEpisode userCardEpisode;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCardEpisode = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int cardEpisodeId;
				string scenarioStatus;
				string[] scenarioStatusReasons;
				bool isNotSkipped;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					cardEpisodeId = 0;
					scenarioStatus = null;
					scenarioStatusReasons = null;
					isNotSkipped = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								isNotSkipped = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								scenarioStatusReasons = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								scenarioStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								cardEpisodeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					cardEpisodeId = 0;
					scenarioStatus = null;
					scenarioStatusReasons = null;
					isNotSkipped = false;
				}
				readSize = num7 - offset;
				userCardEpisode = new global::Sekai.UserCardEpisode();
				userCardEpisode.cardEpisodeId = cardEpisodeId;
				userCardEpisode.scenarioStatus = scenarioStatus;
				userCardEpisode.scenarioStatusReasons = scenarioStatusReasons;
				userCardEpisode.isNotSkipped = isNotSkipped;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userCardEpisode).OnAfterDeserialize();
			}
			return userCardEpisode;
		}
	}
}
