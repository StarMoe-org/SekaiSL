using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterTopicFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterTopic>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterTopicFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "topicType", 1 },
				{ "topicTypeId", 2 },
				{ "releaseConditionId", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("topicType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("topicTypeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterTopic value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.topicType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.topicTypeId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterTopic Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterTopic masterTopic;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterTopic = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string topicType;
				int topicTypeId;
				int releaseConditionId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					topicType = null;
					topicTypeId = 0;
					releaseConditionId = 0;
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
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								topicTypeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								topicType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					topicType = null;
					topicTypeId = 0;
					releaseConditionId = 0;
				}
				readSize = num7 - offset;
				masterTopic = new global::Sekai.MasterTopic();
				masterTopic.id = id;
				masterTopic.topicType = topicType;
				masterTopic.topicTypeId = topicTypeId;
				masterTopic.releaseConditionId = releaseConditionId;
				masterTopic.OnAfterDeserialize();
			}
			return masterTopic;
		}
	}
}
