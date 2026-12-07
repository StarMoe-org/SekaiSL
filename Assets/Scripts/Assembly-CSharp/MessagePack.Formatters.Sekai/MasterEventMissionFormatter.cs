using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterEventMissionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterEventMission>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterEventMissionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventId", 1 },
				{ "eventMissionSelectableRewardGroupId", 2 },
				{ "seq", 3 },
				{ "eventMissionType", 4 },
				{ "eventMissionCategory", 5 },
				{ "requirement1", 6 },
				{ "requirement2", 7 },
				{ "sentence", 8 },
				{ "rewards", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissionSelectableRewardGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissionCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requirement1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requirement2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sentence"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterEventMission value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventMissionSelectableRewardGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.eventMissionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.eventMissionCategory, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requirement1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requirement2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.sentence, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMissionReward[]>().Serialize(ref bytes, num, value.rewards, formatterResolver);
		}

		public global::Sekai.MasterEventMission Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterEventMission masterEventMission;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterEventMission = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int eventId;
				int eventMissionSelectableRewardGroupId;
				int seq;
				string eventMissionType;
				string eventMissionCategory;
				int requirement;
				int requirement2;
				string sentence;
				global::Sekai.MasterMissionReward[] rewards;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					eventId = 0;
					eventMissionSelectableRewardGroupId = 0;
					seq = 0;
					eventMissionType = null;
					eventMissionCategory = null;
					requirement = 0;
					requirement2 = 0;
					sentence = null;
					rewards = null;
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
								rewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMissionReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								sentence = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								requirement2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								requirement = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								eventMissionCategory = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								eventMissionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								eventMissionSelectableRewardGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					eventId = 0;
					eventMissionSelectableRewardGroupId = 0;
					seq = 0;
					eventMissionType = null;
					eventMissionCategory = null;
					requirement = 0;
					requirement2 = 0;
					sentence = null;
					rewards = null;
				}
				readSize = num7 - offset;
				masterEventMission = new global::Sekai.MasterEventMission();
				masterEventMission.id = id;
				masterEventMission.eventId = eventId;
				masterEventMission.eventMissionSelectableRewardGroupId = eventMissionSelectableRewardGroupId;
				masterEventMission.seq = seq;
				masterEventMission.eventMissionType = eventMissionType;
				masterEventMission.eventMissionCategory = eventMissionCategory;
				masterEventMission.requirement1 = requirement;
				masterEventMission.requirement2 = requirement2;
				masterEventMission.sentence = sentence;
				masterEventMission.rewards = rewards;
			}
			return masterEventMission;
		}
	}
}
