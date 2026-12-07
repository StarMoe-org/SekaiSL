using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterMusicAllFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterMusicAll>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMusicAllFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "music", 1 },
				{ "musicArtist", 2 },
				{ "musicDifficulties", 3 },
				{ "musicVocals", 4 },
				{ "musicAchievements", 5 },
				{ "musicVideoCharacters", 6 },
				{ "isLimitedTimeMusic", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("music"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicArtist"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficulties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVideoCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isLimitedTimeMusic")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterMusicAll value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusic>().Serialize(ref bytes, num, value.music, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicArtist>().Serialize(ref bytes, num, value.musicArtist, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDifficulty[]>().Serialize(ref bytes, num, value.musicDifficulties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVocal[]>().Serialize(ref bytes, num, value.musicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAchievement[]>().Serialize(ref bytes, num, value.musicAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>>().Serialize(ref bytes, num, value.musicVideoCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isLimitedTimeMusic);
		}

		public global::Sekai.MasterMusicAll Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterMusicAll masterMusicAll;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMusicAll = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				global::Sekai.MasterMusic music;
				global::Sekai.MasterMusicArtist musicArtist;
				global::Sekai.MasterMusicDifficulty[] musicDifficulties;
				global::Sekai.MasterMusicVocal[] musicVocals;
				global::Sekai.MasterMusicAchievement[] musicAchievements;
				global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter> musicVideoCharacters;
				bool isLimitedTimeMusic;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					music = null;
					musicArtist = null;
					musicDifficulties = null;
					musicVocals = null;
					musicAchievements = null;
					musicVideoCharacters = null;
					isLimitedTimeMusic = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								isLimitedTimeMusic = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 6:
								musicVideoCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								musicAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								musicVocals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVocal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								musicDifficulties = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDifficulty[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								musicArtist = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicArtist>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								music = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusic>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					music = null;
					musicArtist = null;
					musicDifficulties = null;
					musicVocals = null;
					musicAchievements = null;
					musicVideoCharacters = null;
					isLimitedTimeMusic = false;
				}
				readSize = num7 - offset;
				masterMusicAll = new global::Sekai.MasterMusicAll();
				masterMusicAll.id = id;
				masterMusicAll.music = music;
				masterMusicAll.musicArtist = musicArtist;
				masterMusicAll.musicDifficulties = musicDifficulties;
				masterMusicAll.musicVocals = musicVocals;
				masterMusicAll.musicAchievements = musicAchievements;
				masterMusicAll.musicVideoCharacters = musicVideoCharacters;
				masterMusicAll.isLimitedTimeMusic = isLimitedTimeMusic;
			}
			return masterMusicAll;
		}
	}
}
