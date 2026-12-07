using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserRankingFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserRanking>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserRankingFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "score", 1 },
				{ "rank", 2 },
				{ "isOwn", 3 },
				{ "name", 4 },
				{ "userCard", 5 },
				{ "userProfile", 6 },
				{ "userProfileHonors", 7 },
				{ "userCheerfulCarnival", 8 },
				{ "userRankMatchSeason", 9 },
				{ "userHonorMissions", 10 },
				{ "userPlayerFrames", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isOwn"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCard"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfileHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCheerfulCarnival"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRankMatchSeason"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlayerFrames")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserRanking value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.score);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.rank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isOwn);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard>().Serialize(ref bytes, num, value.userCard, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Serialize(ref bytes, num, value.userProfile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Serialize(ref bytes, num, value.userProfileHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRankMatchSeason>().Serialize(ref bytes, num, value.userRankMatchSeason, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Serialize(ref bytes, num, value.userHonorMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserPlayerFrame[]>().Serialize(ref bytes, num, value.userPlayerFrames, formatterResolver);
		}

		public global::Sekai.UserRanking Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserRanking userRanking;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userRanking = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				long score;
				long rank;
				bool isOwn;
				string name;
				global::Sekai.UserCard userCard;
				global::Sekai.UserProfile userProfile;
				global::Sekai.UserProfileHonor[] userProfileHonors;
				global::Sekai.UserRankMatchSeason userRankMatchSeason;
				global::Sekai.UserHonorMission[] userHonorMissions;
				global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = 0L;
					score = 0L;
					rank = 0L;
					isOwn = false;
					name = null;
					userCard = null;
					userProfile = null;
					userProfileHonors = null;
					userRankMatchSeason = null;
					userHonorMissions = null;
					userPlayerFrames = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 11u)
						{
							switch (value)
							{
							case 11:
								userPlayerFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserPlayerFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								userHonorMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								userRankMatchSeason = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRankMatchSeason>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
								break;
							case 7:
								userProfileHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								userProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								userCard = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								isOwn = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								rank = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								score = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					score = 0L;
					rank = 0L;
					isOwn = false;
					name = null;
					userCard = null;
					userProfile = null;
					userProfileHonors = null;
					userRankMatchSeason = null;
					userHonorMissions = null;
					userPlayerFrames = null;
				}
				readSize = num7 - offset;
				userRanking = new global::Sekai.UserRanking();
				userRanking.userId = userId;
				userRanking.score = score;
				userRanking.rank = rank;
				userRanking.isOwn = isOwn;
				userRanking.name = name;
				userRanking.userCard = userCard;
				userRanking.userProfile = userProfile;
				userRanking.userProfileHonors = userProfileHonors;
				userRanking.userRankMatchSeason = userRankMatchSeason;
				userRanking.userHonorMissions = userHonorMissions;
				userRanking.userPlayerFrames = userPlayerFrames;
			}
			return userRanking;
		}
	}
}
