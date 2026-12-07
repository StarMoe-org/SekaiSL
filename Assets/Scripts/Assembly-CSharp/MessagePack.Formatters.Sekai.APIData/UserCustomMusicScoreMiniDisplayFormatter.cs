using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserCustomMusicScoreMiniDisplayFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCustomMusicScoreMiniDisplayFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userCustomMusicScoreId", 0 },
				{ "title", 1 },
				{ "authorId", 2 },
				{ "authorName", 3 },
				{ "playLevel", 4 },
				{ "musicDifficulty", 5 },
				{ "userCustomMusicScorePath", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("authorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("authorName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficulty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScorePath")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userCustomMusicScoreId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.authorId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.authorName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicDifficulty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userCustomMusicScorePath, formatterResolver);
		}

		public global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay userCustomMusicScoreMiniDisplay;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCustomMusicScoreMiniDisplay = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string userCustomMusicScoreId;
				string title;
				long authorId;
				string authorName;
				int playLevel;
				string musicDifficulty;
				string userCustomMusicScorePath;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userCustomMusicScoreId = null;
					title = null;
					authorId = 0L;
					authorName = null;
					playLevel = 0;
					musicDifficulty = null;
					userCustomMusicScorePath = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								userCustomMusicScorePath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								musicDifficulty = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								playLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								authorName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								authorId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								userCustomMusicScoreId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userCustomMusicScoreId = null;
					title = null;
					authorId = 0L;
					authorName = null;
					playLevel = 0;
					musicDifficulty = null;
					userCustomMusicScorePath = null;
				}
				readSize = num7 - offset;
				userCustomMusicScoreMiniDisplay = new global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay();
				userCustomMusicScoreMiniDisplay.userCustomMusicScoreId = userCustomMusicScoreId;
				userCustomMusicScoreMiniDisplay.title = title;
				userCustomMusicScoreMiniDisplay.authorId = authorId;
				userCustomMusicScoreMiniDisplay.authorName = authorName;
				userCustomMusicScoreMiniDisplay.playLevel = playLevel;
				userCustomMusicScoreMiniDisplay.musicDifficulty = musicDifficulty;
				userCustomMusicScoreMiniDisplay.userCustomMusicScorePath = userCustomMusicScorePath;
			}
			return userCustomMusicScoreMiniDisplay;
		}
	}
}
