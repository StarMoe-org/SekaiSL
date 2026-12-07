using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserCardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserCard>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "cardId", 1 },
				{ "level", 2 },
				{ "exp", 3 },
				{ "totalExp", 4 },
				{ "skillLevel", 5 },
				{ "skillExp", 6 },
				{ "totalSkillExp", 7 },
				{ "masterRank", 8 },
				{ "specialTrainingStatus", 9 },
				{ "defaultImage", 10 },
				{ "duplicateCount", 11 },
				{ "createdAt", 12 },
				{ "episodes", 13 }
			};
			____stringByteKeys = new byte[14][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("level"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalSkillExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialTrainingStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("defaultImage"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("duplicateCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("createdAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodes")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserCard value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 14) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.level);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.exp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.skillLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.skillExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalSkillExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.masterRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.specialTrainingStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.defaultImage, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.duplicateCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.createdAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserCardEpisode[]>().Serialize(ref bytes, num, value.episodes, formatterResolver);
		}

		public global::Sekai.UserCard Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserCard userCard;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCard = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				int cardId;
				int level;
				int exp;
				int totalExp;
				int skillLevel;
				int skillExp;
				int totalSkillExp;
				int masterRank;
				string specialTrainingStatus;
				string defaultImage;
				int duplicateCount;
				long createdAt;
				global::Sekai.UserCardEpisode[] episodes;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = 0L;
					cardId = 0;
					level = 0;
					exp = 0;
					totalExp = 0;
					skillLevel = 0;
					skillExp = 0;
					totalSkillExp = 0;
					masterRank = 0;
					specialTrainingStatus = null;
					defaultImage = null;
					duplicateCount = 0;
					createdAt = 0L;
					episodes = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 13u)
						{
							switch (value)
							{
							case 13:
								episodes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCardEpisode[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								createdAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 11:
								duplicateCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 10:
								defaultImage = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								specialTrainingStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								masterRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								totalSkillExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								skillExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								skillLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								totalExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								exp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								level = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								cardId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					userId = 0L;
					cardId = 0;
					level = 0;
					exp = 0;
					totalExp = 0;
					skillLevel = 0;
					skillExp = 0;
					totalSkillExp = 0;
					masterRank = 0;
					specialTrainingStatus = null;
					defaultImage = null;
					duplicateCount = 0;
					createdAt = 0L;
					episodes = null;
				}
				readSize = num7 - offset;
				userCard = new global::Sekai.UserCard();
				userCard.userId = userId;
				userCard.cardId = cardId;
				userCard.level = level;
				userCard.exp = exp;
				userCard.totalExp = totalExp;
				userCard.skillLevel = skillLevel;
				userCard.skillExp = skillExp;
				userCard.totalSkillExp = totalSkillExp;
				userCard.masterRank = masterRank;
				userCard.specialTrainingStatus = specialTrainingStatus;
				userCard.defaultImage = defaultImage;
				userCard.duplicateCount = duplicateCount;
				userCard.createdAt = createdAt;
				userCard.episodes = episodes;
			}
			return userCard;
		}
	}
}
