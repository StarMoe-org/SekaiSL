using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterBeginnerMissionV2Formatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterBeginnerMissionV2>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterBeginnerMissionV2Formatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "sentence", 2 },
				{ "beginnerMissionV2Type", 3 },
				{ "conditionValue", 4 },
				{ "beginnerMissionV2Category", 5 },
				{ "requirement", 6 },
				{ "rewards", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sentence"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissionV2Type"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("conditionValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissionV2Category"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requirement"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterBeginnerMissionV2 value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.sentence, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.beginnerMissionV2Type, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.conditionValue);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.beginnerMissionV2Category, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requirement);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
		}

		public global::Sekai.MasterBeginnerMissionV2 Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterBeginnerMissionV2 masterBeginnerMissionV;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterBeginnerMissionV = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int seq;
				string sentence;
				string beginnerMissionV2Type;
				int conditionValue;
				string beginnerMissionV2Category;
				int requirement;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					seq = 0;
					sentence = null;
					beginnerMissionV2Type = null;
					conditionValue = 0;
					beginnerMissionV2Category = null;
					requirement = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
								break;
							case 6:
								requirement = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								beginnerMissionV2Category = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								conditionValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								beginnerMissionV2Type = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								sentence = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					seq = 0;
					sentence = null;
					beginnerMissionV2Type = null;
					conditionValue = 0;
					beginnerMissionV2Category = null;
					requirement = 0;
				}
				readSize = num7 - offset;
				masterBeginnerMissionV = new global::Sekai.MasterBeginnerMissionV2();
				masterBeginnerMissionV.id = id;
				masterBeginnerMissionV.seq = seq;
				masterBeginnerMissionV.sentence = sentence;
				masterBeginnerMissionV.beginnerMissionV2Type = beginnerMissionV2Type;
				masterBeginnerMissionV.conditionValue = conditionValue;
				masterBeginnerMissionV.beginnerMissionV2Category = beginnerMissionV2Category;
				masterBeginnerMissionV.requirement = requirement;
			}
			return masterBeginnerMissionV;
		}
	}
}
