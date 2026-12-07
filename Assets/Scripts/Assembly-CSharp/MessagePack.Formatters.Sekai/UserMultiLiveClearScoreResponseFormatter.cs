using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserMultiLiveClearScoreResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserMultiLiveClearScoreResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMultiLiveClearScoreResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "musicDifficultyId", 1 },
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
				{ "mvpFlg", 12 },
				{ "superStarFlg", 13 },
				{ "clearType", 14 }
			};
			____stringByteKeys = new byte[15][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyId"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mvpFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("superStarFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("clearType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserMultiLiveClearScoreResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 15) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicDifficultyId);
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
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.mvpFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.superStarFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.clearType, formatterResolver);
		}

		public global::Sekai.UserMultiLiveClearScoreResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserMultiLiveClearScoreResponse userMultiLiveClearScoreResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMultiLiveClearScoreResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				int musicDifficultyId;
				int score;
				bool fullPerfectFlg;
				bool mvpFlg;
				int perfectCount;
				int greatCount;
				bool superStarFlg;
				int goodCount;
				int badCount;
				int missCount;
				int maxCombo;
				bool highScoreFlg;
				bool fullComboFlg;
				string clearType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = 0L;
					musicDifficultyId = 0;
					score = 0;
					fullPerfectFlg = false;
					mvpFlg = false;
					perfectCount = 0;
					greatCount = 0;
					superStarFlg = false;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					maxCombo = 0;
					highScoreFlg = false;
					fullComboFlg = false;
					clearType = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 14u)
						{
							switch (value)
							{
							case 14:
								clearType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 13:
								superStarFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 12:
								mvpFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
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
								musicDifficultyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					musicDifficultyId = 0;
					score = 0;
					fullPerfectFlg = false;
					mvpFlg = false;
					perfectCount = 0;
					greatCount = 0;
					superStarFlg = false;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					maxCombo = 0;
					highScoreFlg = false;
					fullComboFlg = false;
					clearType = null;
				}
				readSize = num7 - offset;
				userMultiLiveClearScoreResponse = new global::Sekai.UserMultiLiveClearScoreResponse();
				userMultiLiveClearScoreResponse.userId = userId;
				userMultiLiveClearScoreResponse.musicDifficultyId = musicDifficultyId;
				userMultiLiveClearScoreResponse.score = score;
				userMultiLiveClearScoreResponse.fullPerfectFlg = fullPerfectFlg;
				userMultiLiveClearScoreResponse.mvpFlg = mvpFlg;
				userMultiLiveClearScoreResponse.perfectCount = perfectCount;
				userMultiLiveClearScoreResponse.greatCount = greatCount;
				userMultiLiveClearScoreResponse.superStarFlg = superStarFlg;
				userMultiLiveClearScoreResponse.goodCount = goodCount;
				userMultiLiveClearScoreResponse.badCount = badCount;
				userMultiLiveClearScoreResponse.missCount = missCount;
				userMultiLiveClearScoreResponse.maxCombo = maxCombo;
				userMultiLiveClearScoreResponse.highScoreFlg = highScoreFlg;
				userMultiLiveClearScoreResponse.fullComboFlg = fullComboFlg;
				userMultiLiveClearScoreResponse.clearType = clearType;
			}
			return userMultiLiveClearScoreResponse;
		}
	}
}
