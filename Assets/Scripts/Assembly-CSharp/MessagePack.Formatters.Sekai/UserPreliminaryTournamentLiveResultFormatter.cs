using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserPreliminaryTournamentLiveResultFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserPreliminaryTournamentLiveResult>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserPreliminaryTournamentLiveResultFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "preliminaryTournamentMusicId", 0 },
				{ "preliminaryTournamentId", 1 },
				{ "score", 2 },
				{ "scoreRank", 3 },
				{ "perfectCount", 4 },
				{ "greatCount", 5 },
				{ "goodCount", 6 },
				{ "badCount", 7 },
				{ "missCount", 8 },
				{ "comboCount", 9 },
				{ "scoreUpdatedAt", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("preliminaryTournamentMusicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("preliminaryTournamentId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("perfectCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("greatCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("goodCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("badCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("missCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("comboCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreUpdatedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserPreliminaryTournamentLiveResult value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.preliminaryTournamentMusicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.preliminaryTournamentId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.score);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scoreRank, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.perfectCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.greatCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.goodCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.badCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.missCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.comboCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.scoreUpdatedAt);
		}

		public global::Sekai.UserPreliminaryTournamentLiveResult Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserPreliminaryTournamentLiveResult userPreliminaryTournamentLiveResult;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userPreliminaryTournamentLiveResult = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int preliminaryTournamentMusicId;
				int preliminaryTournamentId;
				int score;
				string scoreRank;
				int perfectCount;
				int greatCount;
				int goodCount;
				int badCount;
				int missCount;
				int comboCount;
				long scoreUpdatedAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					preliminaryTournamentMusicId = 0;
					preliminaryTournamentId = 0;
					score = 0;
					scoreRank = null;
					perfectCount = 0;
					greatCount = 0;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					comboCount = 0;
					scoreUpdatedAt = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								scoreUpdatedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 9:
								comboCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								missCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								badCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								goodCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								greatCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								perfectCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								scoreRank = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								score = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								preliminaryTournamentId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								preliminaryTournamentMusicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					preliminaryTournamentMusicId = 0;
					preliminaryTournamentId = 0;
					score = 0;
					scoreRank = null;
					perfectCount = 0;
					greatCount = 0;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					comboCount = 0;
					scoreUpdatedAt = 0L;
				}
				readSize = num7 - offset;
				userPreliminaryTournamentLiveResult = new global::Sekai.UserPreliminaryTournamentLiveResult();
				userPreliminaryTournamentLiveResult.preliminaryTournamentMusicId = preliminaryTournamentMusicId;
				userPreliminaryTournamentLiveResult.preliminaryTournamentId = preliminaryTournamentId;
				userPreliminaryTournamentLiveResult.score = score;
				userPreliminaryTournamentLiveResult.scoreRank = scoreRank;
				userPreliminaryTournamentLiveResult.perfectCount = perfectCount;
				userPreliminaryTournamentLiveResult.greatCount = greatCount;
				userPreliminaryTournamentLiveResult.goodCount = goodCount;
				userPreliminaryTournamentLiveResult.badCount = badCount;
				userPreliminaryTournamentLiveResult.missCount = missCount;
				userPreliminaryTournamentLiveResult.comboCount = comboCount;
				userPreliminaryTournamentLiveResult.scoreUpdatedAt = scoreUpdatedAt;
			}
			return userPreliminaryTournamentLiveResult;
		}
	}
}
