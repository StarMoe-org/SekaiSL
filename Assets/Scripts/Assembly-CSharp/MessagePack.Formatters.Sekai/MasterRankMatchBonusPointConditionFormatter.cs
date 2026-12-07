using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterRankMatchBonusPointConditionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterRankMatchBonusPointCondition>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterRankMatchBonusPointConditionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "rankMatchBonusPointConditionType", 1 },
				{ "rankMatchBonusPointConditionTypeValue", 2 },
				{ "groupId", 3 },
				{ "priority", 4 },
				{ "calcType", 5 },
				{ "bonusPoint", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchBonusPointConditionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchBonusPointConditionTypeValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("priority"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("calcType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonusPoint")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterRankMatchBonusPointCondition value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.rankMatchBonusPointConditionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchBonusPointConditionTypeValue);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.groupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.priority);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.calcType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bonusPoint);
		}

		public global::Sekai.MasterRankMatchBonusPointCondition Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterRankMatchBonusPointCondition masterRankMatchBonusPointCondition;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterRankMatchBonusPointCondition = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string rankMatchBonusPointConditionType;
				int rankMatchBonusPointConditionTypeValue;
				int groupId;
				int priority;
				string calcType;
				int bonusPoint;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					rankMatchBonusPointConditionType = null;
					rankMatchBonusPointConditionTypeValue = 0;
					groupId = 0;
					priority = 0;
					calcType = null;
					bonusPoint = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								bonusPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								calcType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								priority = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								groupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								rankMatchBonusPointConditionTypeValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								rankMatchBonusPointConditionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					rankMatchBonusPointConditionType = null;
					rankMatchBonusPointConditionTypeValue = 0;
					groupId = 0;
					priority = 0;
					calcType = null;
					bonusPoint = 0;
				}
				readSize = num7 - offset;
				masterRankMatchBonusPointCondition = new global::Sekai.MasterRankMatchBonusPointCondition();
				masterRankMatchBonusPointCondition.id = id;
				masterRankMatchBonusPointCondition.rankMatchBonusPointConditionType = rankMatchBonusPointConditionType;
				masterRankMatchBonusPointCondition.rankMatchBonusPointConditionTypeValue = rankMatchBonusPointConditionTypeValue;
				masterRankMatchBonusPointCondition.groupId = groupId;
				masterRankMatchBonusPointCondition.priority = priority;
				masterRankMatchBonusPointCondition.calcType = calcType;
				masterRankMatchBonusPointCondition.bonusPoint = bonusPoint;
			}
			return masterRankMatchBonusPointCondition;
		}
	}
}
