using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiNormalMissionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiNormalMission>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiNormalMissionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiNormalMissionSheetId", 1 },
				{ "seq", 2 },
				{ "sentence", 3 },
				{ "mysekaiNormalMissionType", 4 },
				{ "mysekaiNormalMissionCategory", 5 },
				{ "requirement1", 6 },
				{ "requirement2", 7 },
				{ "conditionValue1", 8 },
				{ "conditionValue2", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionSheetId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sentence"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requirement1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requirement2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("conditionValue1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("conditionValue2")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiNormalMission value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiNormalMissionSheetId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.sentence, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiNormalMissionType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiNormalMissionCategory, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requirement1);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requirement2);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.conditionValue1);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.conditionValue2);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiNormalMission Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiNormalMission masterMysekaiNormalMission;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiNormalMission = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiNormalMissionSheetId;
				int seq;
				string sentence;
				string mysekaiNormalMissionType;
				string mysekaiNormalMissionCategory;
				int requirement;
				int requirement2;
				int conditionValue;
				int conditionValue2;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiNormalMissionSheetId = 0;
					seq = 0;
					sentence = null;
					mysekaiNormalMissionType = null;
					mysekaiNormalMissionCategory = null;
					requirement = 0;
					requirement2 = 0;
					conditionValue = 0;
					conditionValue2 = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								conditionValue2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								conditionValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								requirement2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								requirement = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								mysekaiNormalMissionCategory = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								mysekaiNormalMissionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								sentence = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mysekaiNormalMissionSheetId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiNormalMissionSheetId = 0;
					seq = 0;
					sentence = null;
					mysekaiNormalMissionType = null;
					mysekaiNormalMissionCategory = null;
					requirement = 0;
					requirement2 = 0;
					conditionValue = 0;
					conditionValue2 = 0;
				}
				readSize = num7 - offset;
				masterMysekaiNormalMission = new global::Sekai.ApiData.MasterMysekaiNormalMission();
				masterMysekaiNormalMission.id = id;
				masterMysekaiNormalMission.mysekaiNormalMissionSheetId = mysekaiNormalMissionSheetId;
				masterMysekaiNormalMission.seq = seq;
				masterMysekaiNormalMission.sentence = sentence;
				masterMysekaiNormalMission.mysekaiNormalMissionType = mysekaiNormalMissionType;
				masterMysekaiNormalMission.mysekaiNormalMissionCategory = mysekaiNormalMissionCategory;
				masterMysekaiNormalMission.requirement1 = requirement;
				masterMysekaiNormalMission.requirement2 = requirement2;
				masterMysekaiNormalMission.conditionValue1 = conditionValue;
				masterMysekaiNormalMission.conditionValue2 = conditionValue2;
				masterMysekaiNormalMission.OnAfterDeserialize();
			}
			return masterMysekaiNormalMission;
		}
	}
}
