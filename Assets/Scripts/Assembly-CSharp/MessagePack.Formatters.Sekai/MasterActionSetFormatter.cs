using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterActionSetFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterActionSet>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterActionSetFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "areaId", 1 },
				{ "scriptId", 2 },
				{ "actionSetType", 3 },
				{ "scenarioId", 4 },
				{ "characterIds", 5 },
				{ "specialSeasonId", 6 },
				{ "archivePublishedAt", 7 },
				{ "archiveDisplayType", 8 },
				{ "releaseConditionId", 9 },
				{ "isNextGrade", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scriptId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("actionSetType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scenarioId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasonId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archivePublishedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archiveDisplayType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isNextGrade")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterActionSet value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.areaId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scriptId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.actionSetType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scenarioId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.characterIds, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.specialSeasonId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.archivePublishedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.archiveDisplayType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isNextGrade);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterActionSet Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterActionSet masterActionSet;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterActionSet = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int areaId;
				string scriptId;
				string actionSetType;
				string scenarioId;
				int[] characterIds;
				int specialSeasonId;
				long archivePublishedAt;
				string archiveDisplayType;
				int releaseConditionId;
				bool isNextGrade;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					areaId = 0;
					scriptId = null;
					actionSetType = null;
					scenarioId = null;
					characterIds = null;
					specialSeasonId = 0;
					archivePublishedAt = 0L;
					archiveDisplayType = null;
					releaseConditionId = 0;
					isNextGrade = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								isNextGrade = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 9:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								archiveDisplayType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								archivePublishedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 6:
								specialSeasonId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								characterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								scenarioId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								actionSetType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								scriptId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								areaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					areaId = 0;
					scriptId = null;
					actionSetType = null;
					scenarioId = null;
					characterIds = null;
					specialSeasonId = 0;
					archivePublishedAt = 0L;
					archiveDisplayType = null;
					releaseConditionId = 0;
					isNextGrade = false;
				}
				readSize = num7 - offset;
				masterActionSet = new global::Sekai.MasterActionSet();
				masterActionSet.id = id;
				masterActionSet.areaId = areaId;
				masterActionSet.scriptId = scriptId;
				masterActionSet.actionSetType = actionSetType;
				masterActionSet.scenarioId = scenarioId;
				masterActionSet.characterIds = characterIds;
				masterActionSet.specialSeasonId = specialSeasonId;
				masterActionSet.archivePublishedAt = archivePublishedAt;
				masterActionSet.archiveDisplayType = archiveDisplayType;
				masterActionSet.releaseConditionId = releaseConditionId;
				masterActionSet.isNextGrade = isNextGrade;
				masterActionSet.OnAfterDeserialize();
			}
			return masterActionSet;
		}
	}
}
