using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.CustomProfile;
using Sekai.StoryFavorite;

namespace MessagePack.Formatters.Sekai
{
	public sealed class GetAnotherProfileResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.GetAnotherProfileResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public GetAnotherProfileResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "user", 0 },
				{ "userProfile", 1 },
				{ "userDeck", 2 },
				{ "userCards", 3 },
				{ "userCharacters", 4 },
				{ "userChallengeLiveSoloResult", 5 },
				{ "userChallengeLiveSoloStages", 6 },
				{ "userMusicDifficultyClearCount", 7 },
				{ "userCustomProfileCards", 8 },
				{ "userProfileHonors", 9 },
				{ "userHonors", 10 },
				{ "userBondsHonors", 11 },
				{ "userStoryFavorites", 12 },
				{ "userConfig", 13 },
				{ "userMultiLiveTopScoreCount", 14 },
				{ "totalPower", 15 },
				{ "userHonorMissions", 16 },
				{ "isMysekaiOwnerAcceptVisit", 17 }
			};
			____stringByteKeys = new byte[18][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("user"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userDeck"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicDifficultyClearCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfileHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStoryFavorites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMultiLiveTopScoreCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalPower"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isMysekaiOwnerAcceptVisit")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.GetAnotherProfileResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 18) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUser>().Serialize(ref bytes, num, value.user, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Serialize(ref bytes, num, value.userProfile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck>().Serialize(ref bytes, num, value.userDeck, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserCard[]>().Serialize(ref bytes, num, value.userCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserCharacter[]>().Serialize(ref bytes, num, value.userCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloResult>().Serialize(ref bytes, num, value.userChallengeLiveSoloResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserChallengeLiveSoloStage[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserMusicDifficultyClearCount[]>().Serialize(ref bytes, num, value.userMusicDifficultyClearCount, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileCard[]>().Serialize(ref bytes, num, value.userCustomProfileCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Serialize(ref bytes, num, value.userProfileHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonor[]>().Serialize(ref bytes, num, value.userHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonor[]>().Serialize(ref bytes, num, value.userBondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.StoryFavorite.UserStoryFavorite[]>().Serialize(ref bytes, num, value.userStoryFavorites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserConfig>().Serialize(ref bytes, num, value.userConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserMultiLiveTopScoreCount>().Serialize(ref bytes, num, value.userMultiLiveTopScoreCount, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherTotalPower>().Serialize(ref bytes, num, value.totalPower, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Serialize(ref bytes, num, value.userHonorMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isMysekaiOwnerAcceptVisit);
		}

		public global::Sekai.GetAnotherProfileResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				getAnotherProfileResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.AnotherUser user;
				global::Sekai.UserProfile userProfile;
				global::Sekai.UserDeck userDeck;
				global::Sekai.AnotherUserCard[] userCards;
				global::Sekai.AnotherUserCharacter[] userCharacters;
				global::Sekai.UserChallengeLiveSoloResult userChallengeLiveSoloResult;
				global::Sekai.AnotherUserChallengeLiveSoloStage[] userChallengeLiveSoloStages;
				global::Sekai.AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount;
				global::Sekai.CustomProfile.UserCustomProfileCard[] userCustomProfileCards;
				global::Sekai.UserProfileHonor[] userProfileHonors;
				global::Sekai.UserHonor[] userHonors;
				global::Sekai.UserBondsHonor[] userBondsHonors;
				global::Sekai.StoryFavorite.UserStoryFavorite[] userStoryFavorites;
				global::Sekai.AnotherUserConfig userConfig;
				global::Sekai.AnotherUserMultiLiveTopScoreCount userMultiLiveTopScoreCount;
				global::Sekai.AnotherTotalPower totalPower;
				global::Sekai.UserHonorMission[] userHonorMissions;
				bool isMysekaiOwnerAcceptVisit;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					user = null;
					userProfile = null;
					userDeck = null;
					userCards = null;
					userCharacters = null;
					userChallengeLiveSoloResult = null;
					userChallengeLiveSoloStages = null;
					userMusicDifficultyClearCount = null;
					userCustomProfileCards = null;
					userProfileHonors = null;
					userHonors = null;
					userBondsHonors = null;
					userStoryFavorites = null;
					userConfig = null;
					userMultiLiveTopScoreCount = null;
					totalPower = null;
					userHonorMissions = null;
					isMysekaiOwnerAcceptVisit = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 17u)
						{
							switch (value)
							{
							case 17:
								isMysekaiOwnerAcceptVisit = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 16:
								userHonorMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 15:
								totalPower = formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherTotalPower>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 14:
								userMultiLiveTopScoreCount = formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserMultiLiveTopScoreCount>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 13:
								userConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserConfig>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								userStoryFavorites = formatterResolver.GetFormatterWithVerify<global::Sekai.StoryFavorite.UserStoryFavorite[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								userBondsHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								userHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								userProfileHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								userCustomProfileCards = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								userMusicDifficultyClearCount = formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserMusicDifficultyClearCount[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								userChallengeLiveSoloStages = formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserChallengeLiveSoloStage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								userChallengeLiveSoloResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloResult>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								userCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userCards = formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUserCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								userDeck = formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								user = formatterResolver.GetFormatterWithVerify<global::Sekai.AnotherUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					user = null;
					userProfile = null;
					userDeck = null;
					userCards = null;
					userCharacters = null;
					userChallengeLiveSoloResult = null;
					userChallengeLiveSoloStages = null;
					userMusicDifficultyClearCount = null;
					userCustomProfileCards = null;
					userProfileHonors = null;
					userHonors = null;
					userBondsHonors = null;
					userStoryFavorites = null;
					userConfig = null;
					userMultiLiveTopScoreCount = null;
					totalPower = null;
					userHonorMissions = null;
					isMysekaiOwnerAcceptVisit = false;
				}
				readSize = num7 - offset;
				getAnotherProfileResponse = new global::Sekai.GetAnotherProfileResponse();
				getAnotherProfileResponse.user = user;
				getAnotherProfileResponse.userProfile = userProfile;
				getAnotherProfileResponse.userDeck = userDeck;
				getAnotherProfileResponse.userCards = userCards;
				getAnotherProfileResponse.userCharacters = userCharacters;
				getAnotherProfileResponse.userChallengeLiveSoloResult = userChallengeLiveSoloResult;
				getAnotherProfileResponse.userChallengeLiveSoloStages = userChallengeLiveSoloStages;
				getAnotherProfileResponse.userMusicDifficultyClearCount = userMusicDifficultyClearCount;
				getAnotherProfileResponse.userCustomProfileCards = userCustomProfileCards;
				getAnotherProfileResponse.userProfileHonors = userProfileHonors;
				getAnotherProfileResponse.userHonors = userHonors;
				getAnotherProfileResponse.userBondsHonors = userBondsHonors;
				getAnotherProfileResponse.userStoryFavorites = userStoryFavorites;
				getAnotherProfileResponse.userConfig = userConfig;
				getAnotherProfileResponse.userMultiLiveTopScoreCount = userMultiLiveTopScoreCount;
				getAnotherProfileResponse.totalPower = totalPower;
				getAnotherProfileResponse.userHonorMissions = userHonorMissions;
				getAnotherProfileResponse.isMysekaiOwnerAcceptVisit = isMysekaiOwnerAcceptVisit;
			}
			return getAnotherProfileResponse;
		}
	}
}
