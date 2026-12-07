using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterLiveMissionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterLiveMission>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterLiveMissionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "liveMissionPeriodId", 1 },
				{ "liveMissionType", 2 },
				{ "requirement", 3 },
				{ "rewards", 4 },
				{ "sentence", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPeriodId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requirement"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sentence")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterLiveMission value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.liveMissionPeriodId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.liveMissionType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requirement);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMissionReward[]>().Serialize(ref bytes, num, value.rewards, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.sentence, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterLiveMission Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterLiveMission masterLiveMission;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterLiveMission = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int liveMissionPeriodId;
				string liveMissionType;
				int requirement;
				global::Sekai.MasterMissionReward[] rewards;
				string sentence;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					liveMissionPeriodId = 0;
					liveMissionType = null;
					requirement = 0;
					rewards = null;
					sentence = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								sentence = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								rewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMissionReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								requirement = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								liveMissionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								liveMissionPeriodId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					liveMissionPeriodId = 0;
					liveMissionType = null;
					requirement = 0;
					rewards = null;
					sentence = null;
				}
				readSize = num7 - offset;
				masterLiveMission = new global::Sekai.MasterLiveMission();
				masterLiveMission.id = id;
				masterLiveMission.liveMissionPeriodId = liveMissionPeriodId;
				masterLiveMission.liveMissionType = liveMissionType;
				masterLiveMission.requirement = requirement;
				masterLiveMission.rewards = rewards;
				masterLiveMission.sentence = sentence;
				masterLiveMission.OnAfterDeserialize();
			}
			return masterLiveMission;
		}
	}
}
