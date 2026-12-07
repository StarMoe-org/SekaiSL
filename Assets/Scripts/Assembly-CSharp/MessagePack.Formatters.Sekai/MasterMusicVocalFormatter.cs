using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterMusicVocalFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterMusicVocal>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMusicVocalFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "musicId", 1 },
				{ "musicVocalType", 2 },
				{ "seq", 3 },
				{ "releaseConditionId", 4 },
				{ "caption", 5 },
				{ "characters", 6 },
				{ "assetbundleName", 7 },
				{ "specialSeasonId", 8 },
				{ "archivePublishedAt", 9 },
				{ "archiveDisplayType", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocalType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("caption"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasonId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archivePublishedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archiveDisplayType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterMusicVocal value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicVocalType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.caption, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVocalCharacter[]>().Serialize(ref bytes, num, value.characters, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.specialSeasonId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.archivePublishedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.archiveDisplayType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterMusicVocal Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterMusicVocal masterMusicVocal;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMusicVocal = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int musicId;
				string musicVocalType;
				int seq;
				int releaseConditionId;
				string caption;
				global::Sekai.MasterMusicVocalCharacter[] characters;
				string assetbundleName;
				int specialSeasonId;
				long archivePublishedAt;
				string archiveDisplayType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					musicId = 0;
					musicVocalType = null;
					seq = 0;
					releaseConditionId = 0;
					caption = null;
					characters = null;
					assetbundleName = null;
					specialSeasonId = 0;
					archivePublishedAt = 0L;
					archiveDisplayType = null;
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
								archiveDisplayType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								archivePublishedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 8:
								specialSeasonId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								characters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVocalCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								caption = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								musicVocalType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					musicId = 0;
					musicVocalType = null;
					seq = 0;
					releaseConditionId = 0;
					caption = null;
					characters = null;
					assetbundleName = null;
					specialSeasonId = 0;
					archivePublishedAt = 0L;
					archiveDisplayType = null;
				}
				readSize = num7 - offset;
				masterMusicVocal = new global::Sekai.MasterMusicVocal();
				masterMusicVocal.id = id;
				masterMusicVocal.musicId = musicId;
				masterMusicVocal.musicVocalType = musicVocalType;
				masterMusicVocal.seq = seq;
				masterMusicVocal.releaseConditionId = releaseConditionId;
				masterMusicVocal.caption = caption;
				masterMusicVocal.characters = characters;
				masterMusicVocal.assetbundleName = assetbundleName;
				masterMusicVocal.specialSeasonId = specialSeasonId;
				masterMusicVocal.archivePublishedAt = archivePublishedAt;
				masterMusicVocal.archiveDisplayType = archiveDisplayType;
				masterMusicVocal.OnAfterDeserialize();
			}
			return masterMusicVocal;
		}
	}
}
