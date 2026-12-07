using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.CustomProfile;
using Sekai.StoryFavorite;

namespace MessagePack.Formatters.Sekai
{
	public sealed class GetUserProfileResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.GetUserProfileResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public GetUserProfileResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "user", 0 },
				{ "userProfile", 1 },
				{ "userDecks", 2 },
				{ "userCards", 3 },
				{ "userMusics", 4 },
				{ "userMusicResults", 5 },
				{ "userCharacters", 6 },
				{ "userChallengeLiveSoloResults", 7 },
				{ "userChallengeLiveSoloStages", 8 },
				{ "userAreaItems", 9 },
				{ "userHonors", 10 },
				{ "userStoryFavorites", 11 },
				{ "userCustomProfileCards", 12 },
				{ "userProfileHonors", 13 },
				{ "userBondsHonors", 14 },
				{ "userConfig", 15 }
			};
			____stringByteKeys = new byte[16][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("user"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAreaItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStoryFavorites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfileHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userConfig")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.GetUserProfileResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 16) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserData>().Serialize(ref bytes, num, value.user, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Serialize(ref bytes, num, value.userProfile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck[]>().Serialize(ref bytes, num, value.userDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard[]>().Serialize(ref bytes, num, value.userCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusic[]>().Serialize(ref bytes, num, value.userMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicResult[]>().Serialize(ref bytes, num, value.userMusicResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacter[]>().Serialize(ref bytes, num, value.userCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloResult[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloStage[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAreaItem[]>().Serialize(ref bytes, num, value.userAreaItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonor[]>().Serialize(ref bytes, num, value.userHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.StoryFavorite.UserStoryFavorite[]>().Serialize(ref bytes, num, value.userStoryFavorites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileCard[]>().Serialize(ref bytes, num, value.userCustomProfileCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Serialize(ref bytes, num, value.userProfileHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonor[]>().Serialize(ref bytes, num, value.userBondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserConfig>().Serialize(ref bytes, num, value.userConfig, formatterResolver);
		}

		public global::Sekai.GetUserProfileResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.GetUserProfileResponse getUserProfileResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				getUserProfileResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserData user;
				global::Sekai.UserProfile userProfile;
				global::Sekai.UserDeck[] userDecks;
				global::Sekai.UserCard[] userCards;
				global::Sekai.UserMusic[] userMusics;
				global::Sekai.UserMusicResult[] userMusicResults;
				global::Sekai.UserCharacter[] userCharacters;
				global::Sekai.UserChallengeLiveSoloResult[] userChallengeLiveSoloResults;
				global::Sekai.UserChallengeLiveSoloStage[] userChallengeLiveSoloStages;
				global::Sekai.UserAreaItem[] userAreaItems;
				global::Sekai.UserHonor[] userHonors;
				global::Sekai.StoryFavorite.UserStoryFavorite[] userStoryFavorites;
				global::Sekai.CustomProfile.UserCustomProfileCard[] userCustomProfileCards;
				global::Sekai.UserProfileHonor[] userProfileHonors;
				global::Sekai.UserBondsHonor[] userBondsHonors;
				global::Sekai.UserConfig userConfig;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					user = null;
					userProfile = null;
					userDecks = null;
					userCards = null;
					userMusics = null;
					userMusicResults = null;
					userCharacters = null;
					userChallengeLiveSoloResults = null;
					userChallengeLiveSoloStages = null;
					userAreaItems = null;
					userHonors = null;
					userStoryFavorites = null;
					userCustomProfileCards = null;
					userProfileHonors = null;
					userBondsHonors = null;
					userConfig = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 15u)
						{
							switch (value)
							{
							case 15:
								userConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.UserConfig>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 14:
								userBondsHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 13:
								userProfileHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								userCustomProfileCards = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								userStoryFavorites = formatterResolver.GetFormatterWithVerify<global::Sekai.StoryFavorite.UserStoryFavorite[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								userHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								userAreaItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAreaItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								userChallengeLiveSoloStages = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloStage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								userChallengeLiveSoloResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloResult[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								userCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								userMusicResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicResult[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								userMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userCards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								userDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								user = formatterResolver.GetFormatterWithVerify<global::Sekai.UserData>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userDecks = null;
					userCards = null;
					userMusics = null;
					userMusicResults = null;
					userCharacters = null;
					userChallengeLiveSoloResults = null;
					userChallengeLiveSoloStages = null;
					userAreaItems = null;
					userHonors = null;
					userStoryFavorites = null;
					userCustomProfileCards = null;
					userProfileHonors = null;
					userBondsHonors = null;
					userConfig = null;
				}
				readSize = num7 - offset;
				getUserProfileResponse = new global::Sekai.GetUserProfileResponse();
				getUserProfileResponse.user = user;
				getUserProfileResponse.userProfile = userProfile;
				getUserProfileResponse.userDecks = userDecks;
				getUserProfileResponse.userCards = userCards;
				getUserProfileResponse.userMusics = userMusics;
				getUserProfileResponse.userMusicResults = userMusicResults;
				getUserProfileResponse.userCharacters = userCharacters;
				getUserProfileResponse.userChallengeLiveSoloResults = userChallengeLiveSoloResults;
				getUserProfileResponse.userChallengeLiveSoloStages = userChallengeLiveSoloStages;
				getUserProfileResponse.userAreaItems = userAreaItems;
				getUserProfileResponse.userHonors = userHonors;
				getUserProfileResponse.userStoryFavorites = userStoryFavorites;
				getUserProfileResponse.userCustomProfileCards = userCustomProfileCards;
				getUserProfileResponse.userProfileHonors = userProfileHonors;
				getUserProfileResponse.userBondsHonors = userBondsHonors;
				getUserProfileResponse.userConfig = userConfig;
			}
			return getUserProfileResponse;
		}
	}
}
