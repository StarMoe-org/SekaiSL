using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserLiveClearResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserLiveClearResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserLiveClearResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "score", 1 },
				{ "perfectCount", 2 },
				{ "greatCount", 3 },
				{ "goodCount", 4 },
				{ "badCount", 5 },
				{ "missCount", 6 },
				{ "maxCombo", 7 },
				{ "highScoreFlg", 8 },
				{ "fullComboFlg", 9 },
				{ "fullPerfectFlg", 10 },
				{ "userExpResult", 11 },
				{ "deckCardExpResults", 12 },
				{ "unitExpResults", 13 },
				{ "userDeck", 14 },
				{ "scoreRankRewards", 15 },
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
				{ "bondsUpdateExpResults", 26 },
				{ "userEventDeviceTransferRestrict", 27 },
				{ "userLivePoint", 28 },
				{ "isEventMaintenance", 29 },
				{ "isInBreakTime", 30 },
				{ "customMusicScoreLiveResult", 31 }
			};
			____stringByteKeys = new byte[32][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("perfectCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("greatCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("goodCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("badCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("missCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maxCombo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("highScoreFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fullComboFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fullPerfectFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userExpResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deckCardExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userDeck"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreRankRewards"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsUpdateExpResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventDeviceTransferRestrict"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLivePoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEventMaintenance"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isInBreakTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreLiveResult")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserLiveClearResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 32) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.score);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.perfectCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.greatCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.goodCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.badCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.missCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxCombo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.highScoreFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fullComboFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fullPerfectFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Serialize(ref bytes, num, value.userExpResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.DeckCardUpdateExpResult[]>().Serialize(ref bytes, num, value.deckCardExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UnitUpdateExpResult[]>().Serialize(ref bytes, num, value.unitExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck>().Serialize(ref bytes, num, value.userDeck, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.scoreRankRewards, formatterResolver);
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
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsUpdateExpResult[]>().Serialize(ref bytes, num, value.bondsUpdateExpResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRestrictInfo>().Serialize(ref bytes, num, value.userEventDeviceTransferRestrict, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserLivePoint>().Serialize(ref bytes, num, value.userLivePoint, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEventMaintenance);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isInBreakTime);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.CustomMusicScoreLiveResultResponse>().Serialize(ref bytes, num, value.customMusicScoreLiveResult, formatterResolver);
		}

		public global::Sekai.UserLiveClearResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserLiveClearResponse userLiveClearResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userLiveClearResponse = null;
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
				global::Sekai.UserResource[] scoreRankRewards;
				global::Sekai.UserDeck userDeck;
				global::Sekai.UnitUpdateExpResult[] unitExpResults;
				global::Sekai.DeckCardUpdateExpResult[] deckCardExpResults;
				global::Sekai.UpdateExpResult userExpResult;
				bool fullComboFlg;
				bool highScoreFlg;
				int maxCombo;
				int missCount;
				int badCount;
				int goodCount;
				int greatCount;
				bool fullPerfectFlg;
				int perfectCount;
				int score;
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
					scoreRankRewards = null;
					userDeck = null;
					unitExpResults = null;
					deckCardExpResults = null;
					userExpResult = null;
					fullComboFlg = false;
					highScoreFlg = false;
					maxCombo = 0;
					missCount = 0;
					badCount = 0;
					goodCount = 0;
					greatCount = 0;
					fullPerfectFlg = false;
					perfectCount = 0;
					score = 0;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 31u)
						{
							switch (value)
							{
							case 31:
								customMusicScoreLiveResult = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.CustomMusicScoreLiveResultResponse>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 30:
								isInBreakTime = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 29:
								isEventMaintenance = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 28:
								userLivePoint = formatterResolver.GetFormatterWithVerify<global::Sekai.UserLivePoint>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 27:
								userEventDeviceTransferRestrict = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRestrictInfo>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 26:
								bondsUpdateExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
								scoreRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 14:
								userDeck = formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								unitExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UnitUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								deckCardExpResults = formatterResolver.GetFormatterWithVerify<global::Sekai.DeckCardUpdateExpResult[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								userExpResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								fullPerfectFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 9:
								fullComboFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 8:
								highScoreFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 7:
								maxCombo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 6:
								missCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 5:
								badCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 4:
								goodCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								greatCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								perfectCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								score = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					scoreRankRewards = null;
					userDeck = null;
					unitExpResults = null;
					deckCardExpResults = null;
					userExpResult = null;
					fullComboFlg = false;
					highScoreFlg = false;
					maxCombo = 0;
					missCount = 0;
					badCount = 0;
					goodCount = 0;
					greatCount = 0;
					fullPerfectFlg = false;
					perfectCount = 0;
					score = 0;
					updatedResources = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userLiveClearResponse = new global::Sekai.UserLiveClearResponse();
				userLiveClearResponse.updatedResources = updatedResources;
				userLiveClearResponse.score = score;
				userLiveClearResponse.perfectCount = perfectCount;
				userLiveClearResponse.fullPerfectFlg = fullPerfectFlg;
				userLiveClearResponse.greatCount = greatCount;
				userLiveClearResponse.goodCount = goodCount;
				userLiveClearResponse.badCount = badCount;
				userLiveClearResponse.missCount = missCount;
				userLiveClearResponse.maxCombo = maxCombo;
				userLiveClearResponse.highScoreFlg = highScoreFlg;
				userLiveClearResponse.fullComboFlg = fullComboFlg;
				userLiveClearResponse.userExpResult = userExpResult;
				userLiveClearResponse.deckCardExpResults = deckCardExpResults;
				userLiveClearResponse.unitExpResults = unitExpResults;
				userLiveClearResponse.userDeck = userDeck;
				userLiveClearResponse.scoreRankRewards = scoreRankRewards;
				userLiveClearResponse.playerRankRewards = playerRankRewards;
				userLiveClearResponse.limitedTermScoreRankRewards = limitedTermScoreRankRewards;
				userLiveClearResponse.boost = boost;
				userLiveClearResponse.beforeEventPoint = beforeEventPoint;
				userLiveClearResponse.afterEventPoint = afterEventPoint;
				userLiveClearResponse.beforeEventItemQuantity = beforeEventItemQuantity;
				userLiveClearResponse.afterEventItemQuantity = afterEventItemQuantity;
				userLiveClearResponse.beforeWorldBloomChapterPoint = beforeWorldBloomChapterPoint;
				userLiveClearResponse.afterWorldBloomChapterPoint = afterWorldBloomChapterPoint;
				userLiveClearResponse.worldBloomChapterNo = worldBloomChapterNo;
				userLiveClearResponse.bondsUpdateExpResults = bondsUpdateExpResults;
				userLiveClearResponse.userEventDeviceTransferRestrict = userEventDeviceTransferRestrict;
				userLiveClearResponse.userLivePoint = userLivePoint;
				userLiveClearResponse.isEventMaintenance = isEventMaintenance;
				userLiveClearResponse.isInBreakTime = isInBreakTime;
				userLiveClearResponse.customMusicScoreLiveResult = customMusicScoreLiveResult;
			}
			return userLiveClearResponse;
		}
	}
}
