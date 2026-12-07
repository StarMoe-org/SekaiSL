using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserPreliminaryTournamentLiveClearResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserPreliminaryTournamentLiveClearResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserPreliminaryTournamentLiveClearResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "scoreRank", 1 },
				{ "score", 2 },
				{ "perfectCount", 3 },
				{ "greatCount", 4 },
				{ "goodCount", 5 },
				{ "badCount", 6 },
				{ "missCount", 7 },
				{ "maxCombo", 8 },
				{ "highScoreFlg", 9 },
				{ "fullComboFlg", 10 },
				{ "fullPerfectFlg", 11 },
				{ "preliminaryTournamentId", 12 }
			};
			____stringByteKeys = new byte[13][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreRank"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("preliminaryTournamentId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserPreliminaryTournamentLiveClearResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 13) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scoreRank, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.score);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.perfectCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.greatCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.goodCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.badCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.missCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxCombo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.highScoreFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fullComboFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fullPerfectFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.preliminaryTournamentId);
		}

		public global::Sekai.UserPreliminaryTournamentLiveClearResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserPreliminaryTournamentLiveClearResponse userPreliminaryTournamentLiveClearResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userPreliminaryTournamentLiveClearResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				string scoreRank;
				int score;
				int perfectCount;
				bool fullPerfectFlg;
				int greatCount;
				int goodCount;
				int badCount;
				int missCount;
				int maxCombo;
				bool highScoreFlg;
				bool fullComboFlg;
				int preliminaryTournamentId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
					scoreRank = null;
					score = 0;
					perfectCount = 0;
					fullPerfectFlg = false;
					greatCount = 0;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					maxCombo = 0;
					highScoreFlg = false;
					fullComboFlg = false;
					preliminaryTournamentId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 12u)
						{
							switch (value)
							{
							case 12:
								preliminaryTournamentId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 11:
								fullPerfectFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 10:
								fullComboFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 9:
								highScoreFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								maxCombo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								missCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								badCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								goodCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								greatCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								perfectCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								score = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								scoreRank = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					updatedResources = null;
					scoreRank = null;
					score = 0;
					perfectCount = 0;
					fullPerfectFlg = false;
					greatCount = 0;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					maxCombo = 0;
					highScoreFlg = false;
					fullComboFlg = false;
					preliminaryTournamentId = 0;
				}
				readSize = num7 - offset;
				userPreliminaryTournamentLiveClearResponse = new global::Sekai.UserPreliminaryTournamentLiveClearResponse();
				userPreliminaryTournamentLiveClearResponse.updatedResources = updatedResources;
				userPreliminaryTournamentLiveClearResponse.scoreRank = scoreRank;
				userPreliminaryTournamentLiveClearResponse.score = score;
				userPreliminaryTournamentLiveClearResponse.perfectCount = perfectCount;
				userPreliminaryTournamentLiveClearResponse.fullPerfectFlg = fullPerfectFlg;
				userPreliminaryTournamentLiveClearResponse.greatCount = greatCount;
				userPreliminaryTournamentLiveClearResponse.goodCount = goodCount;
				userPreliminaryTournamentLiveClearResponse.badCount = badCount;
				userPreliminaryTournamentLiveClearResponse.missCount = missCount;
				userPreliminaryTournamentLiveClearResponse.maxCombo = maxCombo;
				userPreliminaryTournamentLiveClearResponse.highScoreFlg = highScoreFlg;
				userPreliminaryTournamentLiveClearResponse.fullComboFlg = fullComboFlg;
				userPreliminaryTournamentLiveClearResponse.preliminaryTournamentId = preliminaryTournamentId;
			}
			return userPreliminaryTournamentLiveClearResponse;
		}
	}
}
