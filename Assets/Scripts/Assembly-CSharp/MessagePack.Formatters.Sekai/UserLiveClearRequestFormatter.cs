using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserLiveClearRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserLiveClearRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserLiveClearRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "score", 0 },
				{ "perfectCount", 1 },
				{ "greatCount", 2 },
				{ "goodCount", 3 },
				{ "badCount", 4 },
				{ "missCount", 5 },
				{ "maxCombo", 6 },
				{ "life", 7 },
				{ "tapCount", 8 },
				{ "musicCategoryName", 9 },
				{ "isMirrored", 10 },
				{ "ingameCutinCharacterArchiveVoiceGroupIds", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("perfectCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("greatCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("goodCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("badCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("missCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maxCombo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("life"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tapCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategoryName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isMirrored"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutinCharacterArchiveVoiceGroupIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserLiveClearRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.score);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.perfectCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.greatCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.goodCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.badCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.missCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxCombo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.life);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tapCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicCategoryName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isMirrored);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.ingameCutinCharacterArchiveVoiceGroupIds, formatterResolver);
		}

		public global::Sekai.UserLiveClearRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserLiveClearRequest userLiveClearRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userLiveClearRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int score;
				int perfectCount;
				int greatCount;
				int goodCount;
				int badCount;
				int missCount;
				int maxCombo;
				int life;
				int tapCount;
				string musicCategoryName;
				bool isMirrored;
				global::System.Collections.Generic.List<int> ingameCutinCharacterArchiveVoiceGroupIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					score = 0;
					perfectCount = 0;
					greatCount = 0;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					maxCombo = 0;
					life = 0;
					tapCount = 0;
					musicCategoryName = null;
					isMirrored = false;
					ingameCutinCharacterArchiveVoiceGroupIds = null;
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
								ingameCutinCharacterArchiveVoiceGroupIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								isMirrored = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 9:
								musicCategoryName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								tapCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								life = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								maxCombo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								missCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								badCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								goodCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								greatCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								perfectCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								score = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					score = 0;
					perfectCount = 0;
					greatCount = 0;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					maxCombo = 0;
					life = 0;
					tapCount = 0;
					musicCategoryName = null;
					isMirrored = false;
					ingameCutinCharacterArchiveVoiceGroupIds = null;
				}
				readSize = num7 - offset;
				userLiveClearRequest = new global::Sekai.UserLiveClearRequest();
				userLiveClearRequest.score = score;
				userLiveClearRequest.perfectCount = perfectCount;
				userLiveClearRequest.greatCount = greatCount;
				userLiveClearRequest.goodCount = goodCount;
				userLiveClearRequest.badCount = badCount;
				userLiveClearRequest.missCount = missCount;
				userLiveClearRequest.maxCombo = maxCombo;
				userLiveClearRequest.life = life;
				userLiveClearRequest.tapCount = tapCount;
				userLiveClearRequest.musicCategoryName = musicCategoryName;
				userLiveClearRequest.isMirrored = isMirrored;
				userLiveClearRequest.ingameCutinCharacterArchiveVoiceGroupIds = ingameCutinCharacterArchiveVoiceGroupIds;
			}
			return userLiveClearRequest;
		}
	}
}
