using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterMasterLessonFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterMasterLesson>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMasterLessonFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "cardRarityType", 0 },
				{ "masterRank", 1 },
				{ "power1BonusFixed", 2 },
				{ "power2BonusFixed", 3 },
				{ "power3BonusFixed", 4 },
				{ "characterRankExp", 5 },
				{ "costs", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardRarityType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power1BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power2BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power3BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRankExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costs")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterMasterLesson value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.cardRarityType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.masterRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.power1BonusFixed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.power2BonusFixed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.power3BonusFixed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterRankExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLessonCost[]>().Serialize(ref bytes, num, value.costs, formatterResolver);
		}

		public global::Sekai.MasterMasterLesson Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterMasterLesson masterMasterLesson;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMasterLesson = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string cardRarityType;
				int masterRank;
				int power1BonusFixed;
				int power2BonusFixed;
				int power3BonusFixed;
				int characterRankExp;
				global::Sekai.MasterLessonCost[] costs;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					cardRarityType = null;
					masterRank = 0;
					power1BonusFixed = 0;
					power2BonusFixed = 0;
					power3BonusFixed = 0;
					characterRankExp = 0;
					costs = null;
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
								costs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLessonCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								characterRankExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								power3BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								power2BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								power1BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								masterRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								cardRarityType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					cardRarityType = null;
					masterRank = 0;
					power1BonusFixed = 0;
					power2BonusFixed = 0;
					power3BonusFixed = 0;
					characterRankExp = 0;
					costs = null;
				}
				readSize = num7 - offset;
				masterMasterLesson = new global::Sekai.MasterMasterLesson();
				masterMasterLesson.cardRarityType = cardRarityType;
				masterMasterLesson.masterRank = masterRank;
				masterMasterLesson.power1BonusFixed = power1BonusFixed;
				masterMasterLesson.power2BonusFixed = power2BonusFixed;
				masterMasterLesson.power3BonusFixed = power3BonusFixed;
				masterMasterLesson.characterRankExp = characterRankExp;
				masterMasterLesson.costs = costs;
			}
			return masterMasterLesson;
		}
	}
}
