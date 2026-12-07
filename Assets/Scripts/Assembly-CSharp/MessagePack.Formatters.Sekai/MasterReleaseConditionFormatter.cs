using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterReleaseConditionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterReleaseCondition>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterReleaseConditionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "sentence", 1 },
				{ "releaseConditionType", 2 },
				{ "releaseConditionTypeId", 3 },
				{ "releaseConditionTypeId2", 4 },
				{ "releaseConditionTypeLevel", 5 },
				{ "releaseConditionTypeQuantity", 6 },
				{ "releaseConditionTypeDate", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sentence"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionTypeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionTypeId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionTypeLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionTypeQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionTypeDate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterReleaseCondition value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.sentence, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.releaseConditionType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionTypeId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.releaseConditionTypeId2, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionTypeLevel);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionTypeQuantity);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.releaseConditionTypeDate);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterReleaseCondition Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterReleaseCondition masterReleaseCondition;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterReleaseCondition = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long releaseConditionTypeDate;
				int releaseConditionTypeQuantity;
				int releaseConditionTypeLevel;
				int? releaseConditionTypeId;
				int releaseConditionTypeId2;
				string releaseConditionType;
				string sentence;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					releaseConditionTypeDate = 0L;
					releaseConditionTypeQuantity = 0;
					releaseConditionTypeLevel = 0;
					releaseConditionTypeId = null;
					releaseConditionTypeId2 = 0;
					releaseConditionType = null;
					sentence = null;
					id = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								releaseConditionTypeDate = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 6:
								releaseConditionTypeQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 5:
								releaseConditionTypeLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 4:
								releaseConditionTypeId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								releaseConditionTypeId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								releaseConditionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								sentence = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					releaseConditionTypeDate = 0L;
					releaseConditionTypeQuantity = 0;
					releaseConditionTypeLevel = 0;
					releaseConditionTypeId = null;
					releaseConditionTypeId2 = 0;
					releaseConditionType = null;
					sentence = null;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterReleaseCondition = new global::Sekai.MasterReleaseCondition();
				masterReleaseCondition.id = id;
				masterReleaseCondition.sentence = sentence;
				masterReleaseCondition.releaseConditionType = releaseConditionType;
				masterReleaseCondition.releaseConditionTypeId = releaseConditionTypeId2;
				masterReleaseCondition.releaseConditionTypeId2 = releaseConditionTypeId;
				masterReleaseCondition.releaseConditionTypeLevel = releaseConditionTypeLevel;
				masterReleaseCondition.releaseConditionTypeQuantity = releaseConditionTypeQuantity;
				masterReleaseCondition.releaseConditionTypeDate = releaseConditionTypeDate;
				masterReleaseCondition.OnAfterDeserialize();
			}
			return masterReleaseCondition;
		}
	}
}
