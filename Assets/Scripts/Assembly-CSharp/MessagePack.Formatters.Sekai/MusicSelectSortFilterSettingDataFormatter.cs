using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicSelectSortFilterSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicSelectSortFilterSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MusicSelectSortFilterSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "ClearFilterType", 0 },
				{ "SortType", 1 },
				{ "UnCheckedFilterMVTypes", 2 },
				{ "MusicFilterType", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ClearFilterType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UnCheckedFilterMVTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MusicFilterType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicSelectSortFilterSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectClearFilterType>().Serialize(ref bytes, num, value.ClearFilterType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortType>().Serialize(ref bytes, num, value.SortType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectMVFilterType[]>().Serialize(ref bytes, num, value.UnCheckedFilterMVTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectMusicFilterType>().Serialize(ref bytes, num, value.MusicFilterType, formatterResolver);
		}

		public global::Sekai.MusicSelectSortFilterSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicSelectSortFilterSettingData musicSelectSortFilterSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				musicSelectSortFilterSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.MusicSelectClearFilterType clearFilterType;
				global::Sekai.MusicSelectSortType sortType;
				global::Sekai.MusicSelectMVFilterType[] unCheckedFilterMVTypes;
				global::Sekai.MusicSelectMusicFilterType musicFilterType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					clearFilterType = global::Sekai.MusicSelectClearFilterType.None;
					sortType = global::Sekai.MusicSelectSortType.Default;
					unCheckedFilterMVTypes = null;
					musicFilterType = global::Sekai.MusicSelectMusicFilterType.None;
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
								musicFilterType = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectMusicFilterType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								unCheckedFilterMVTypes = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectMVFilterType[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								sortType = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								clearFilterType = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectClearFilterType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					clearFilterType = global::Sekai.MusicSelectClearFilterType.None;
					sortType = global::Sekai.MusicSelectSortType.Default;
					unCheckedFilterMVTypes = null;
					musicFilterType = global::Sekai.MusicSelectMusicFilterType.None;
				}
				readSize = num7 - offset;
				musicSelectSortFilterSettingData = new global::Sekai.MusicSelectSortFilterSettingData();
				musicSelectSortFilterSettingData.ClearFilterType = clearFilterType;
				musicSelectSortFilterSettingData.SortType = sortType;
				musicSelectSortFilterSettingData.UnCheckedFilterMVTypes = unCheckedFilterMVTypes;
				musicSelectSortFilterSettingData.MusicFilterType = musicFilterType;
			}
			return musicSelectSortFilterSettingData;
		}
	}
}
