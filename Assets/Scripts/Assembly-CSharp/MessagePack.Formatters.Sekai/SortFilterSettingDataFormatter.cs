using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SortFilterSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SortFilterSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SortFilterSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "FilterUnit", 0 },
				{ "FilterAttribute", 1 },
				{ "FilterEpisode", 2 },
				{ "FilterAnotherCutIn", 3 },
				{ "UnCheckedFilterRarityTypes", 4 },
				{ "unCheckedFilterSkillTypes", 5 },
				{ "FilterCostumeTypes", 6 },
				{ "SortKey", 7 },
				{ "CheckedCharacterIds", 8 },
				{ "SortOrderByAsc", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterUnit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterAttribute"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterEpisode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterAnotherCutIn"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UnCheckedFilterRarityTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unCheckedFilterSkillTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterCostumeTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortKey"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CheckedCharacterIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortOrderByAsc")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SortFilterSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterUnit>().Serialize(ref bytes, num, value.FilterUnit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterAttribute>().Serialize(ref bytes, num, value.FilterAttribute, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterEpisode>().Serialize(ref bytes, num, value.FilterEpisode, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterAnotherCutIn>().Serialize(ref bytes, num, value.FilterAnotherCutIn, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardRarityFilterType[]>().Serialize(ref bytes, num, value.UnCheckedFilterRarityTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SkillFilterType[]>().Serialize(ref bytes, num, value.unCheckedFilterSkillTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterCostumeType[]>().Serialize(ref bytes, num, value.FilterCostumeTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.SortKey>().Serialize(ref bytes, num, value.SortKey, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.UnCheckedCharacterIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.SortOrderByAsc);
		}

		public global::Sekai.SortFilterSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SortFilterSettingData sortFilterSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				sortFilterSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.CardList.FilterUnit filterUnit;
				global::Sekai.CardList.FilterAttribute filterAttribute;
				global::Sekai.CardList.FilterEpisode filterEpisode;
				global::Sekai.CardList.FilterAnotherCutIn filterAnotherCutIn;
				global::Sekai.CardRarityFilterType[] unCheckedFilterRarityTypes;
				global::Sekai.SkillFilterType[] unCheckedFilterSkillTypes;
				global::Sekai.CardList.FilterCostumeType[] filterCostumeTypes;
				global::Sekai.CardList.SortKey sortKey;
				int[] unCheckedCharacterIds;
				bool sortOrderByAsc;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					filterUnit = global::Sekai.CardList.FilterUnit.All;
					filterAttribute = global::Sekai.CardList.FilterAttribute.All;
					filterEpisode = global::Sekai.CardList.FilterEpisode.All;
					filterAnotherCutIn = global::Sekai.CardList.FilterAnotherCutIn.All;
					unCheckedFilterRarityTypes = null;
					unCheckedFilterSkillTypes = null;
					filterCostumeTypes = null;
					sortKey = global::Sekai.CardList.SortKey.Get;
					unCheckedCharacterIds = null;
					sortOrderByAsc = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								sortOrderByAsc = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								unCheckedCharacterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								sortKey = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.SortKey>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								filterCostumeTypes = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterCostumeType[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								unCheckedFilterSkillTypes = formatterResolver.GetFormatterWithVerify<global::Sekai.SkillFilterType[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								unCheckedFilterRarityTypes = formatterResolver.GetFormatterWithVerify<global::Sekai.CardRarityFilterType[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								filterAnotherCutIn = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterAnotherCutIn>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								filterEpisode = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterEpisode>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								filterAttribute = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterAttribute>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								filterUnit = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterUnit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					filterUnit = global::Sekai.CardList.FilterUnit.All;
					filterAttribute = global::Sekai.CardList.FilterAttribute.All;
					filterEpisode = global::Sekai.CardList.FilterEpisode.All;
					filterAnotherCutIn = global::Sekai.CardList.FilterAnotherCutIn.All;
					unCheckedFilterRarityTypes = null;
					unCheckedFilterSkillTypes = null;
					filterCostumeTypes = null;
					sortKey = global::Sekai.CardList.SortKey.Get;
					unCheckedCharacterIds = null;
					sortOrderByAsc = false;
				}
				readSize = num7 - offset;
				sortFilterSettingData = new global::Sekai.SortFilterSettingData();
				sortFilterSettingData.FilterUnit = filterUnit;
				sortFilterSettingData.FilterAttribute = filterAttribute;
				sortFilterSettingData.FilterEpisode = filterEpisode;
				sortFilterSettingData.FilterAnotherCutIn = filterAnotherCutIn;
				sortFilterSettingData.UnCheckedFilterRarityTypes = unCheckedFilterRarityTypes;
				sortFilterSettingData.unCheckedFilterSkillTypes = unCheckedFilterSkillTypes;
				sortFilterSettingData.FilterCostumeTypes = filterCostumeTypes;
				sortFilterSettingData.SortKey = sortKey;
				sortFilterSettingData.UnCheckedCharacterIds = unCheckedCharacterIds;
				sortFilterSettingData.SortOrderByAsc = sortOrderByAsc;
			}
			return sortFilterSettingData;
		}
	}
}
