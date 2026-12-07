using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicSelectLastSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicSelectLastSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MusicSelectLastSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "MusicId", 0 },
				{ "DifficultyType", 1 },
				{ "CategoryTabType", 2 },
				{ "MusicSelectViewMode", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MusicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("DifficultyType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CategoryTabType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MusicSelectViewMode")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicSelectLastSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MusicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicDifficulty>().Serialize(ref bytes, num, value.DifficultyType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CategoryTabType>().Serialize(ref bytes, num, value.CategoryTabType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MusicListViewMode>().Serialize(ref bytes, num, value.MusicSelectViewMode, formatterResolver);
		}

		public global::Sekai.MusicSelectLastSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicSelectLastSettingData musicSelectLastSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				musicSelectLastSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.CategoryTabType categoryTabType;
				global::Sekai.MusicListViewMode musicSelectViewMode;
				int musicId;
				global::Sekai.MusicDifficulty difficultyType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					categoryTabType = global::Sekai.CategoryTabType.ALL;
					musicSelectViewMode = global::Sekai.MusicListViewMode.List;
					musicId = 0;
					difficultyType = global::Sekai.MusicDifficulty.none;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								musicSelectViewMode = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicListViewMode>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								categoryTabType = formatterResolver.GetFormatterWithVerify<global::Sekai.CategoryTabType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								difficultyType = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicDifficulty>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					categoryTabType = global::Sekai.CategoryTabType.ALL;
					musicSelectViewMode = global::Sekai.MusicListViewMode.List;
					musicId = 0;
					difficultyType = global::Sekai.MusicDifficulty.none;
				}
				readSize = num7 - offset;
				musicSelectLastSettingData = new global::Sekai.MusicSelectLastSettingData();
				musicSelectLastSettingData.CategoryTabType = categoryTabType;
				musicSelectLastSettingData.MusicSelectViewMode = musicSelectViewMode;
				musicSelectLastSettingData.MusicId = musicId;
				musicSelectLastSettingData.DifficultyType = difficultyType;
			}
			return musicSelectLastSettingData;
		}
	}
}
