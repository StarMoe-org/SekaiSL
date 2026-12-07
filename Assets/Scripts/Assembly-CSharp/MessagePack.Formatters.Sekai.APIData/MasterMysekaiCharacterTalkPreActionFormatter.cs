using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCharacterTalkPreActionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCharacterTalkPreActionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiCharacterTalkId", 1 },
				{ "mysekaiCharacterTalkTweetId", 2 },
				{ "mysekaiCharacterTalkFixtureTimelineGroupId", 3 },
				{ "mysekaiCharacterTalkFreeTimelineGroupId", 4 },
				{ "mysekaiCharacterTalkFixtureTogetherCommunicationId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureTimelineGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFreeTimelineGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureTogetherCommunicationId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkTweetId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkFixtureTimelineGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkFreeTimelineGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkFixtureTogetherCommunicationId);
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreAction;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCharacterTalkPreAction = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiCharacterTalkId;
				int mysekaiCharacterTalkTweetId;
				int mysekaiCharacterTalkFixtureTimelineGroupId;
				int mysekaiCharacterTalkFreeTimelineGroupId;
				int mysekaiCharacterTalkFixtureTogetherCommunicationId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					mysekaiCharacterTalkId = 0;
					mysekaiCharacterTalkTweetId = 0;
					mysekaiCharacterTalkFixtureTimelineGroupId = 0;
					mysekaiCharacterTalkFreeTimelineGroupId = 0;
					mysekaiCharacterTalkFixtureTogetherCommunicationId = 0;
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
								mysekaiCharacterTalkFixtureTogetherCommunicationId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								mysekaiCharacterTalkFreeTimelineGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								mysekaiCharacterTalkFixtureTimelineGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								mysekaiCharacterTalkTweetId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								mysekaiCharacterTalkId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					id = 0;
					mysekaiCharacterTalkId = 0;
					mysekaiCharacterTalkTweetId = 0;
					mysekaiCharacterTalkFixtureTimelineGroupId = 0;
					mysekaiCharacterTalkFreeTimelineGroupId = 0;
					mysekaiCharacterTalkFixtureTogetherCommunicationId = 0;
				}
				readSize = num6 - offset;
				masterMysekaiCharacterTalkPreAction = new global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction();
				masterMysekaiCharacterTalkPreAction.id = id;
				masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkId = mysekaiCharacterTalkId;
				masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkTweetId = mysekaiCharacterTalkTweetId;
				masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkFixtureTimelineGroupId = mysekaiCharacterTalkFixtureTimelineGroupId;
				masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkFreeTimelineGroupId = mysekaiCharacterTalkFreeTimelineGroupId;
				masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkFixtureTogetherCommunicationId = mysekaiCharacterTalkFixtureTogetherCommunicationId;
			}
			return masterMysekaiCharacterTalkPreAction;
		}
	}
}
