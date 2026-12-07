using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserMultiLiveClearResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserMultiLiveClearResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMultiLiveClearResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "scoreRank", 1 },
				{ "multiScoreRank", 2 },
				{ "totalScore", 3 },
				{ "user1", 4 },
				{ "user2", 5 },
				{ "user3", 6 },
				{ "user4", 7 },
				{ "user5", 8 },
				{ "userExpResult", 9 },
				{ "deckCardExpResults", 10 },
				{ "unitExpResults", 11 },
				{ "userDeck", 12 },
				{ "userMusicAchievements", 13 },
				{ "scoreRankRewards", 14 },
				{ "superFeverRewards", 15 },
				{ "playerRankRewards", 16 },
				{ "limitedTermScoreRankRewards", 17 },
				{ "boost", 18 },
				{ "beforeEventPoint", 19 },
				{ "afterEventPoint", 20 },
				{ "beforeEventItemQuantity", 21 },
				{ "afterEventItemQuantity", 22 },
				{ "beforeWorldBloomChapterPoint", 23 },
				{ "afterWorldBloomChapterPoint", 24 },
				{ "worldBloomChapterNo", 25 },
				{ "isNuisance", 26 },
				{ "activeUserIds", 27 },
				{ "bondsUpdateExpResults", 28 },
				{ "userEventDeviceTransferRestrict", 29 },
				{ "userLivePoint", 30 },
				{ "isEventMaintenance", 31 },
				{ "isInBreakTime", 32 },
				{ "customMusicScoreLiveResult", 33 }
			};
			____stringByteKeys = new byte[34][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiScoreRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalScore"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("user1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("user2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("user3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("user4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("user5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userExpResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deckCardExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userDeck"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("superFeverRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTermScoreRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeEventPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterEventPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeEventItemQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterEventItemQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeWorldBloomChapterPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterWorldBloomChapterPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isNuisance"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activeUserIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsUpdateExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventDeviceTransferRestrict"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLivePoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEventMaintenance"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isInBreakTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreLiveResult")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserMultiLiveClearResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 34) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scoreRank, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.multiScoreRank, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalScore);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Serialize(ref bytes, num, value.user1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Serialize(ref bytes, num, value.user2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Serialize(ref bytes, num, value.user3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Serialize(ref bytes, num, value.user4, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Serialize(ref bytes, num, value.user5, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Serialize(ref bytes, num, value.userExpResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.DeckCardUpdateExpResult[]>().Serialize(ref bytes, num, value.deckCardExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UnitUpdateExpResult[]>().Serialize(ref bytes, num, value.unitExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck>().Serialize(ref bytes, num, value.userDeck, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicAchievement[]>().Serialize(ref bytes, num, value.userMusicAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.scoreRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.superFeverRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.playerRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.LimitedTermScoreRankRewardResult[]>().Serialize(ref bytes, num, value.limitedTermScoreRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoost>().Serialize(ref bytes, num, value.boost, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeEventPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterEventPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeEventItemQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterEventItemQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeWorldBloomChapterPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterWorldBloomChapterPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.worldBloomChapterNo, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isNuisance);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<long>>().Serialize(ref bytes, num, value.activeUserIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsUpdateExpResult[]>().Serialize(ref bytes, num, value.bondsUpdateExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRestrictInfo>().Serialize(ref bytes, num, value.userEventDeviceTransferRestrict, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserLivePoint>().Serialize(ref bytes, num, value.userLivePoint, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEventMaintenance);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[32]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isInBreakTime);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[33]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.CustomMusicScoreLiveResultResponse>().Serialize(ref bytes, num, value.customMusicScoreLiveResult, formatterResolver);
		}

		public global::Sekai.UserMultiLiveClearResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserMultiLiveClearResponse userMultiLiveClearResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMultiLiveClearResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.CustomMusicScoreLiveResultResponse customMusicScoreLiveResult;
				bool isInBreakTime;
				bool isEventMaintenance;
				global::Sekai.UserLivePoint userLivePoint;
				global::Sekai.UserRestrictInfo userEventDeviceTransferRestrict;
				global::Sekai.UserBondsUpdateExpResult[] bondsUpdateExpResults;
				global::System.Collections.Generic.List<long> activeUserIds;
				bool isNuisance;
				int? worldBloomChapterNo;
				int afterWorldBloomChapterPoint;
				int beforeWorldBloomChapterPoint;
				int afterEventItemQuantity;
				int beforeEventItemQuantity;
				int afterEventPoint;
				int beforeEventPoint;
				global::Sekai.MasterBoost boost;
				global::Sekai.LimitedTermScoreRankRewardResult[] limitedTermScoreRankRewards;
				global::Sekai.UserResource[] playerRankRewards;
				global::Sekai.UserResource[] superFeverRewards;
				global::Sekai.UserResource[] scoreRankRewards;
				global::Sekai.UserMusicAchievement[] userMusicAchievements;
				global::Sekai.UserDeck userDeck;
				global::Sekai.UnitUpdateExpResult[] unitExpResults;
				global::Sekai.DeckCardUpdateExpResult[] deckCardExpResults;
				global::Sekai.UpdateExpResult userExpResult;
				global::Sekai.UserMultiLiveClearScoreResponse user;
				global::Sekai.UserMultiLiveClearScoreResponse user2;
				global::Sekai.UserMultiLiveClearScoreResponse user3;
				global::Sekai.UserMultiLiveClearScoreResponse user4;
				global::Sekai.UserMultiLiveClearScoreResponse user5;
				int totalScore;
				string multiScoreRank;
				string scoreRank;
				global::Sekai.SuiteUser updatedResources;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					customMusicScoreLiveResult = null;
					isInBreakTime = false;
					isEventMaintenance = false;
					userLivePoint = null;
					userEventDeviceTransferRestrict = null;
					bondsUpdateExpResults = null;
					activeUserIds = null;
					isNuisance = false;
					worldBloomChapterNo = null;
					afterWorldBloomChapterPoint = 0;
					beforeWorldBloomChapterPoint = 0;
					afterEventItemQuantity = 0;
					beforeEventItemQuantity = 0;
					afterEventPoint = 0;
					beforeEventPoint = 0;
					boost = null;
					limitedTermScoreRankRewards = null;
					playerRankRewards = null;
					superFeverRewards = null;
					scoreRankRewards = null;
					userMusicAchievements = null;
					userDeck = null;
					unitExpResults = null;
					deckCardExpResults = null;
					userExpResult = null;
					user = null;
					user2 = null;
					user3 = null;
					user4 = null;
					user5 = null;
					totalScore = 0;
					multiScoreRank = null;
					scoreRank = null;
					updatedResources = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 33u)
						{
							switch (value)
							{
							case 33:
								customMusicScoreLiveResult = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.CustomMusicScoreLiveResultResponse>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 32:
								isInBreakTime = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 31:
								isEventMaintenance = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 30:
								userLivePoint = formatterResolver.GetFormatterWithVerify<global::Sekai.UserLivePoint>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 29:
								userEventDeviceTransferRestrict = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRestrictInfo>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 28:
								bondsUpdateExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 27:
								activeUserIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<long>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 26:
								isNuisance = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 25:
								worldBloomChapterNo = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 24:
								afterWorldBloomChapterPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 23:
								beforeWorldBloomChapterPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 22:
								afterEventItemQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 21:
								beforeEventItemQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 20:
								afterEventPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 19:
								beforeEventPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 18:
								boost = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoost>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 17:
								limitedTermScoreRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.LimitedTermScoreRankRewardResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 16:
								playerRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 15:
								superFeverRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 14:
								scoreRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								userMusicAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicAchievement[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								userDeck = formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								unitExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UnitUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								deckCardExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.DeckCardUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 9:
								userExpResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								user = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								user2 = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								user3 = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								user4 = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								user5 = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreResponse>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								totalScore = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								multiScoreRank = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								scoreRank = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					customMusicScoreLiveResult = null;
					isInBreakTime = false;
					isEventMaintenance = false;
					userLivePoint = null;
					userEventDeviceTransferRestrict = null;
					bondsUpdateExpResults = null;
					activeUserIds = null;
					isNuisance = false;
					worldBloomChapterNo = null;
					afterWorldBloomChapterPoint = 0;
					beforeWorldBloomChapterPoint = 0;
					afterEventItemQuantity = 0;
					beforeEventItemQuantity = 0;
					afterEventPoint = 0;
					beforeEventPoint = 0;
					boost = null;
					limitedTermScoreRankRewards = null;
					playerRankRewards = null;
					superFeverRewards = null;
					scoreRankRewards = null;
					userMusicAchievements = null;
					userDeck = null;
					unitExpResults = null;
					deckCardExpResults = null;
					userExpResult = null;
					user = null;
					user2 = null;
					user3 = null;
					user4 = null;
					user5 = null;
					totalScore = 0;
					multiScoreRank = null;
					scoreRank = null;
					updatedResources = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userMultiLiveClearResponse = new global::Sekai.UserMultiLiveClearResponse();
				userMultiLiveClearResponse.updatedResources = updatedResources;
				userMultiLiveClearResponse.scoreRank = scoreRank;
				userMultiLiveClearResponse.multiScoreRank = multiScoreRank;
				userMultiLiveClearResponse.totalScore = totalScore;
				userMultiLiveClearResponse.user1 = user5;
				userMultiLiveClearResponse.user2 = user4;
				userMultiLiveClearResponse.user3 = user3;
				userMultiLiveClearResponse.user4 = user2;
				userMultiLiveClearResponse.user5 = user;
				userMultiLiveClearResponse.userExpResult = userExpResult;
				userMultiLiveClearResponse.deckCardExpResults = deckCardExpResults;
				userMultiLiveClearResponse.unitExpResults = unitExpResults;
				userMultiLiveClearResponse.userDeck = userDeck;
				userMultiLiveClearResponse.userMusicAchievements = userMusicAchievements;
				userMultiLiveClearResponse.scoreRankRewards = scoreRankRewards;
				userMultiLiveClearResponse.superFeverRewards = superFeverRewards;
				userMultiLiveClearResponse.playerRankRewards = playerRankRewards;
				userMultiLiveClearResponse.limitedTermScoreRankRewards = limitedTermScoreRankRewards;
				userMultiLiveClearResponse.boost = boost;
				userMultiLiveClearResponse.beforeEventPoint = beforeEventPoint;
				userMultiLiveClearResponse.afterEventPoint = afterEventPoint;
				userMultiLiveClearResponse.beforeEventItemQuantity = beforeEventItemQuantity;
				userMultiLiveClearResponse.afterEventItemQuantity = afterEventItemQuantity;
				userMultiLiveClearResponse.beforeWorldBloomChapterPoint = beforeWorldBloomChapterPoint;
				userMultiLiveClearResponse.afterWorldBloomChapterPoint = afterWorldBloomChapterPoint;
				userMultiLiveClearResponse.worldBloomChapterNo = worldBloomChapterNo;
				userMultiLiveClearResponse.isNuisance = isNuisance;
				userMultiLiveClearResponse.activeUserIds = activeUserIds;
				userMultiLiveClearResponse.bondsUpdateExpResults = bondsUpdateExpResults;
				userMultiLiveClearResponse.userEventDeviceTransferRestrict = userEventDeviceTransferRestrict;
				userMultiLiveClearResponse.userLivePoint = userLivePoint;
				userMultiLiveClearResponse.isEventMaintenance = isEventMaintenance;
				userMultiLiveClearResponse.isInBreakTime = isInBreakTime;
				userMultiLiveClearResponse.customMusicScoreLiveResult = customMusicScoreLiveResult;
			}
			return userMultiLiveClearResponse;
		}
	}
}
