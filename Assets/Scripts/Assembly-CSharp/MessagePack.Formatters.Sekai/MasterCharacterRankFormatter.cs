using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterCharacterRankFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterCharacterRank>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCharacterRankFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "characterId", 1 },
				{ "characterRank", 2 },
				{ "power1BonusRate", 3 },
				{ "power2BonusRate", 4 },
				{ "power3BonusRate", 5 },
				{ "rewardResourceBoxIds", 6 },
				{ "characterRankAchieveResources", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power1BonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power2BonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power3BonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewardResourceBoxIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRankAchieveResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterCharacterRank value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.power1BonusRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.power2BonusRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.power3BonusRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.rewardResourceBoxIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.CharacterRankAchieveResource[]>().Serialize(ref bytes, num, value.characterRankAchieveResources, formatterResolver);
		}

		public global::Sekai.MasterCharacterRank Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterCharacterRank masterCharacterRank;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCharacterRank = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float power1BonusRate;
				float power2BonusRate;
				float power3BonusRate;
				int id;
				int characterId;
				int characterRank;
				int[] rewardResourceBoxIds;
				global::Sekai.CharacterRankAchieveResource[] characterRankAchieveResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					power1BonusRate = 0f;
					power2BonusRate = 0f;
					power3BonusRate = 0f;
					id = 0;
					characterId = 0;
					characterRank = 0;
					rewardResourceBoxIds = null;
					characterRankAchieveResources = null;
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
								characterRankAchieveResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CharacterRankAchieveResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								rewardResourceBoxIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								power3BonusRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 4:
								power2BonusRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 3:
								power1BonusRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 2:
								characterRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					power1BonusRate = 0f;
					power2BonusRate = 0f;
					power3BonusRate = 0f;
					id = 0;
					characterId = 0;
					characterRank = 0;
					rewardResourceBoxIds = null;
					characterRankAchieveResources = null;
				}
				readSize = num7 - offset;
				masterCharacterRank = new global::Sekai.MasterCharacterRank();
				masterCharacterRank.power1BonusRate = power1BonusRate;
				masterCharacterRank.power2BonusRate = power2BonusRate;
				masterCharacterRank.power3BonusRate = power3BonusRate;
				masterCharacterRank.id = id;
				masterCharacterRank.characterId = characterId;
				masterCharacterRank.characterRank = characterRank;
				masterCharacterRank.rewardResourceBoxIds = rewardResourceBoxIds;
				masterCharacterRank.characterRankAchieveResources = characterRankAchieveResources;
			}
			return masterCharacterRank;
		}
	}
}
