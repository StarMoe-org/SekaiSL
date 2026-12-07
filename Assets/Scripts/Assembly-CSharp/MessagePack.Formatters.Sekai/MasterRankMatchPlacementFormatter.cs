using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterRankMatchPlacementFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterRankMatchPlacement>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterRankMatchPlacementFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "rankMatchPlacementConditionType", 1 },
				{ "rankMatchPlacementConditionTypeValue", 2 },
				{ "tierBehaviorType", 3 },
				{ "tierBehaviorTypeValue", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPlacementConditionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPlacementConditionTypeValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tierBehaviorType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tierBehaviorTypeValue")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterRankMatchPlacement value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.rankMatchPlacementConditionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchPlacementConditionTypeValue);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.tierBehaviorType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tierBehaviorTypeValue);
		}

		public global::Sekai.MasterRankMatchPlacement Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterRankMatchPlacement masterRankMatchPlacement;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterRankMatchPlacement = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string rankMatchPlacementConditionType;
				int rankMatchPlacementConditionTypeValue;
				string tierBehaviorType;
				int tierBehaviorTypeValue;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					rankMatchPlacementConditionType = null;
					rankMatchPlacementConditionTypeValue = 0;
					tierBehaviorType = null;
					tierBehaviorTypeValue = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								tierBehaviorTypeValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								tierBehaviorType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								rankMatchPlacementConditionTypeValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								rankMatchPlacementConditionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					rankMatchPlacementConditionType = null;
					rankMatchPlacementConditionTypeValue = 0;
					tierBehaviorType = null;
					tierBehaviorTypeValue = 0;
				}
				readSize = num7 - offset;
				masterRankMatchPlacement = new global::Sekai.MasterRankMatchPlacement();
				masterRankMatchPlacement.id = id;
				masterRankMatchPlacement.rankMatchPlacementConditionType = rankMatchPlacementConditionType;
				masterRankMatchPlacement.rankMatchPlacementConditionTypeValue = rankMatchPlacementConditionTypeValue;
				masterRankMatchPlacement.tierBehaviorType = tierBehaviorType;
				masterRankMatchPlacement.tierBehaviorTypeValue = tierBehaviorTypeValue;
			}
			return masterRankMatchPlacement;
		}
	}
}
