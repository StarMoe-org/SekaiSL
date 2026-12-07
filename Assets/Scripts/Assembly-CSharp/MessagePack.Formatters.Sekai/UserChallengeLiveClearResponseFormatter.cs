using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserChallengeLiveClearResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserChallengeLiveClearResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserChallengeLiveClearResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "scoreRank", 1 },
				{ "highScoreFlg", 2 },
				{ "fullComboFlg", 3 },
				{ "fullPerfectFlg", 4 },
				{ "userExpResult", 5 },
				{ "deckCardExpResults", 6 },
				{ "unitExpResults", 7 },
				{ "bondsUpdateExpResults", 8 },
				{ "scoreRankRewards", 9 },
				{ "limitedTermScoreRankRewards", 10 },
				{ "playerRankRewards", 11 },
				{ "userChallengeLiveStageResult", 12 },
				{ "userChallengeLiveHighScoreResult", 13 },
				{ "musicAchievementRewards", 14 },
				{ "isActiveColorfulPass", 15 },
				{ "beforeEventPoint", 16 },
				{ "afterEventPoint", 17 },
				{ "beforeEventItemQuantity", 18 },
				{ "afterEventItemQuantity", 19 },
				{ "beforeWorldBloomChapterPoint", 20 },
				{ "afterWorldBloomChapterPoint", 21 },
				{ "worldBloomChapterNo", 22 },
				{ "challengeLivePlayDayRewardStatus", 23 },
				{ "challengeLivePlayDays", 24 },
				{ "challengeLivePlayDayRewards", 25 },
				{ "userEventDeviceTransferRestrict", 26 },
				{ "userLivePoint", 27 },
				{ "isEventMaintenance", 28 }
			};
			____stringByteKeys = new byte[29][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("highScoreFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fullComboFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fullPerfectFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userExpResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deckCardExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsUpdateExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTermScoreRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveStageResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveHighScoreResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAchievementRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isActiveColorfulPass"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeEventPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterEventPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeEventItemQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterEventItemQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeWorldBloomChapterPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterWorldBloomChapterPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePlayDayRewardStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePlayDays"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePlayDayRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventDeviceTransferRestrict"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLivePoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEventMaintenance")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserChallengeLiveClearResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 29) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scoreRank, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.highScoreFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fullComboFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fullPerfectFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Serialize(ref bytes, num, value.userExpResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.DeckCardUpdateExpResult[]>().Serialize(ref bytes, num, value.deckCardExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UnitUpdateExpResult[]>().Serialize(ref bytes, num, value.unitExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsUpdateExpResult[]>().Serialize(ref bytes, num, value.bondsExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.scoreRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.LimitedTermScoreRankRewardResult[]>().Serialize(ref bytes, num, value.limitedTermScoreRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.playerRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveStageResult>().Serialize(ref bytes, num, value.userChallengeLiveStageResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveHighScoreResult>().Serialize(ref bytes, num, value.userChallengeLiveHighScoreResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.musicAchievementRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isActiveColorfulPass);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeEventPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterEventPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeEventItemQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterEventItemQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeWorldBloomChapterPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterWorldBloomChapterPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.worldBloomChapterNo, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.challengeLivePlayDayRewardStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.challengeLivePlayDays);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.challengeLivePlayDayRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRestrictInfo>().Serialize(ref bytes, num, value.userEventDeviceTransferRestrict, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserLivePoint>().Serialize(ref bytes, num, value.userLivePoint, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEventMaintenance);
		}

		public global::Sekai.UserChallengeLiveClearResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserChallengeLiveClearResponse userChallengeLiveClearResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userChallengeLiveClearResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isEventMaintenance;
				global::Sekai.UserLivePoint userLivePoint;
				global::Sekai.UserRestrictInfo userEventDeviceTransferRestrict;
				global::Sekai.UserResource[] challengeLivePlayDayRewards;
				int challengeLivePlayDays;
				string challengeLivePlayDayRewardStatus;
				int? worldBloomChapterNo;
				int afterWorldBloomChapterPoint;
				int beforeWorldBloomChapterPoint;
				int afterEventItemQuantity;
				int beforeEventItemQuantity;
				bool isActiveColorfulPass;
				int afterEventPoint;
				int beforeEventPoint;
				global::Sekai.UserResource[] musicAchievementRewards;
				global::Sekai.UserChallengeLiveHighScoreResult userChallengeLiveHighScoreResult;
				global::Sekai.UserChallengeLiveStageResult userChallengeLiveStageResult;
				global::Sekai.UserResource[] playerRankRewards;
				global::Sekai.LimitedTermScoreRankRewardResult[] limitedTermScoreRankRewards;
				global::Sekai.UserResource[] scoreRankRewards;
				global::Sekai.UserBondsUpdateExpResult[] bondsExpResults;
				global::Sekai.UnitUpdateExpResult[] unitExpResults;
				global::Sekai.DeckCardUpdateExpResult[] deckCardExpResults;
				global::Sekai.UpdateExpResult userExpResult;
				bool fullPerfectFlg;
				bool fullComboFlg;
				bool highScoreFlg;
				string scoreRank;
				global::Sekai.SuiteUser updatedResources;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					isEventMaintenance = false;
					userLivePoint = null;
					userEventDeviceTransferRestrict = null;
					challengeLivePlayDayRewards = null;
					challengeLivePlayDays = 0;
					challengeLivePlayDayRewardStatus = null;
					worldBloomChapterNo = null;
					afterWorldBloomChapterPoint = 0;
					beforeWorldBloomChapterPoint = 0;
					afterEventItemQuantity = 0;
					beforeEventItemQuantity = 0;
					isActiveColorfulPass = false;
					afterEventPoint = 0;
					beforeEventPoint = 0;
					musicAchievementRewards = null;
					userChallengeLiveHighScoreResult = null;
					userChallengeLiveStageResult = null;
					playerRankRewards = null;
					limitedTermScoreRankRewards = null;
					scoreRankRewards = null;
					bondsExpResults = null;
					unitExpResults = null;
					deckCardExpResults = null;
					userExpResult = null;
					fullPerfectFlg = false;
					fullComboFlg = false;
					highScoreFlg = false;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 28u)
						{
							switch (value)
							{
							case 28:
								isEventMaintenance = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 27:
								userLivePoint = formatterResolver.GetFormatterWithVerify<global::Sekai.UserLivePoint>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 26:
								userEventDeviceTransferRestrict = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRestrictInfo>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 25:
								challengeLivePlayDayRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 24:
								challengeLivePlayDays = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 23:
								challengeLivePlayDayRewardStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 22:
								worldBloomChapterNo = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 21:
								afterWorldBloomChapterPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 20:
								beforeWorldBloomChapterPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 19:
								afterEventItemQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 18:
								beforeEventItemQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 17:
								afterEventPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 16:
								beforeEventPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 15:
								isActiveColorfulPass = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 14:
								musicAchievementRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								userChallengeLiveHighScoreResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveHighScoreResult>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								userChallengeLiveStageResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveStageResult>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								playerRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								limitedTermScoreRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.LimitedTermScoreRankRewardResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 9:
								scoreRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								bondsExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								unitExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UnitUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								deckCardExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.DeckCardUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								userExpResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								fullPerfectFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 3:
								fullComboFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 2:
								highScoreFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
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
					isEventMaintenance = false;
					userLivePoint = null;
					userEventDeviceTransferRestrict = null;
					challengeLivePlayDayRewards = null;
					challengeLivePlayDays = 0;
					challengeLivePlayDayRewardStatus = null;
					worldBloomChapterNo = null;
					afterWorldBloomChapterPoint = 0;
					beforeWorldBloomChapterPoint = 0;
					afterEventItemQuantity = 0;
					beforeEventItemQuantity = 0;
					isActiveColorfulPass = false;
					afterEventPoint = 0;
					beforeEventPoint = 0;
					musicAchievementRewards = null;
					userChallengeLiveHighScoreResult = null;
					userChallengeLiveStageResult = null;
					playerRankRewards = null;
					limitedTermScoreRankRewards = null;
					scoreRankRewards = null;
					bondsExpResults = null;
					unitExpResults = null;
					deckCardExpResults = null;
					userExpResult = null;
					fullPerfectFlg = false;
					fullComboFlg = false;
					highScoreFlg = false;
					scoreRank = null;
					updatedResources = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userChallengeLiveClearResponse = new global::Sekai.UserChallengeLiveClearResponse();
				userChallengeLiveClearResponse.updatedResources = updatedResources;
				userChallengeLiveClearResponse.scoreRank = scoreRank;
				userChallengeLiveClearResponse.highScoreFlg = highScoreFlg;
				userChallengeLiveClearResponse.fullComboFlg = fullComboFlg;
				userChallengeLiveClearResponse.fullPerfectFlg = fullPerfectFlg;
				userChallengeLiveClearResponse.userExpResult = userExpResult;
				userChallengeLiveClearResponse.deckCardExpResults = deckCardExpResults;
				userChallengeLiveClearResponse.unitExpResults = unitExpResults;
				userChallengeLiveClearResponse.bondsExpResults = bondsExpResults;
				userChallengeLiveClearResponse.scoreRankRewards = scoreRankRewards;
				userChallengeLiveClearResponse.limitedTermScoreRankRewards = limitedTermScoreRankRewards;
				userChallengeLiveClearResponse.playerRankRewards = playerRankRewards;
				userChallengeLiveClearResponse.userChallengeLiveStageResult = userChallengeLiveStageResult;
				userChallengeLiveClearResponse.userChallengeLiveHighScoreResult = userChallengeLiveHighScoreResult;
				userChallengeLiveClearResponse.musicAchievementRewards = musicAchievementRewards;
				userChallengeLiveClearResponse.beforeEventPoint = beforeEventPoint;
				userChallengeLiveClearResponse.afterEventPoint = afterEventPoint;
				userChallengeLiveClearResponse.isActiveColorfulPass = isActiveColorfulPass;
				userChallengeLiveClearResponse.beforeEventItemQuantity = beforeEventItemQuantity;
				userChallengeLiveClearResponse.afterEventItemQuantity = afterEventItemQuantity;
				userChallengeLiveClearResponse.beforeWorldBloomChapterPoint = beforeWorldBloomChapterPoint;
				userChallengeLiveClearResponse.afterWorldBloomChapterPoint = afterWorldBloomChapterPoint;
				userChallengeLiveClearResponse.worldBloomChapterNo = worldBloomChapterNo;
				userChallengeLiveClearResponse.challengeLivePlayDayRewardStatus = challengeLivePlayDayRewardStatus;
				userChallengeLiveClearResponse.challengeLivePlayDays = challengeLivePlayDays;
				userChallengeLiveClearResponse.challengeLivePlayDayRewards = challengeLivePlayDayRewards;
				userChallengeLiveClearResponse.userEventDeviceTransferRestrict = userEventDeviceTransferRestrict;
				userChallengeLiveClearResponse.userLivePoint = userLivePoint;
				userChallengeLiveClearResponse.isEventMaintenance = isEventMaintenance;
			}
			return userChallengeLiveClearResponse;
		}
	}
}
