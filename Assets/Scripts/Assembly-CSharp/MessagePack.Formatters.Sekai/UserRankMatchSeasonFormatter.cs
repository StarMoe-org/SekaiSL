using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserRankMatchSeasonFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserRankMatchSeason>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserRankMatchSeasonFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "rankMatchSeasonId", 0 },
				{ "rankMatchTierId", 1 },
				{ "tierPoint", 2 },
				{ "totalTierPoint", 3 },
				{ "rank", 4 },
				{ "playCount", 5 },
				{ "consecutiveWinCount", 6 },
				{ "winCount", 7 },
				{ "loseCount", 8 },
				{ "drawCount", 9 },
				{ "penaltyCount", 10 },
				{ "bonusPoint", 11 },
				{ "maxConsecutiveWinCount", 12 },
				{ "playableAt", 13 }
			};
			____stringByteKeys = new byte[14][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTierId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tierPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalTierPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("consecutiveWinCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("winCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("loseCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("drawCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penaltyCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonusPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maxConsecutiveWinCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playableAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserRankMatchSeason value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 14) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchSeasonId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchTierId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tierPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalTierPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.consecutiveWinCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.winCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.loseCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.drawCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.penaltyCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bonusPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxConsecutiveWinCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.playableAt);
		}

		public global::Sekai.UserRankMatchSeason Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserRankMatchSeason userRankMatchSeason;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userRankMatchSeason = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int rankMatchSeasonId;
				int rankMatchTierId;
				int tierPoint;
				int totalTierPoint;
				int rank;
				int playCount;
				int consecutiveWinCount;
				int winCount;
				int loseCount;
				int drawCount;
				int penaltyCount;
				int bonusPoint;
				int maxConsecutiveWinCount;
				long playableAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					rankMatchSeasonId = 0;
					rankMatchTierId = 0;
					tierPoint = 0;
					totalTierPoint = 0;
					rank = 0;
					playCount = 0;
					consecutiveWinCount = 0;
					winCount = 0;
					loseCount = 0;
					drawCount = 0;
					penaltyCount = 0;
					bonusPoint = 0;
					maxConsecutiveWinCount = 0;
					playableAt = 0L;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 13u)
						{
							switch (value)
							{
							case 13:
								playableAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 12:
								maxConsecutiveWinCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 11:
								bonusPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 10:
								penaltyCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 9:
								drawCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 8:
								loseCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 7:
								winCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 6:
								consecutiveWinCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								playCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								rank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								totalTierPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								tierPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								rankMatchTierId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								rankMatchSeasonId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					rankMatchSeasonId = 0;
					rankMatchTierId = 0;
					tierPoint = 0;
					totalTierPoint = 0;
					rank = 0;
					playCount = 0;
					consecutiveWinCount = 0;
					winCount = 0;
					loseCount = 0;
					drawCount = 0;
					penaltyCount = 0;
					bonusPoint = 0;
					maxConsecutiveWinCount = 0;
					playableAt = 0L;
				}
				readSize = num6 - offset;
				userRankMatchSeason = new global::Sekai.UserRankMatchSeason();
				userRankMatchSeason.rankMatchSeasonId = rankMatchSeasonId;
				userRankMatchSeason.rankMatchTierId = rankMatchTierId;
				userRankMatchSeason.tierPoint = tierPoint;
				userRankMatchSeason.totalTierPoint = totalTierPoint;
				userRankMatchSeason.rank = rank;
				userRankMatchSeason.playCount = playCount;
				userRankMatchSeason.consecutiveWinCount = consecutiveWinCount;
				userRankMatchSeason.winCount = winCount;
				userRankMatchSeason.loseCount = loseCount;
				userRankMatchSeason.drawCount = drawCount;
				userRankMatchSeason.penaltyCount = penaltyCount;
				userRankMatchSeason.bonusPoint = bonusPoint;
				userRankMatchSeason.maxConsecutiveWinCount = maxConsecutiveWinCount;
				userRankMatchSeason.playableAt = playableAt;
			}
			return userRankMatchSeason;
		}
	}
}
