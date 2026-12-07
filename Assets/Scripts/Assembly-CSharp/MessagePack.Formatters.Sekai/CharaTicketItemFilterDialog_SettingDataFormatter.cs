using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class CharaTicketItemFilterDialog_SettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CharaTicketItemFilterDialog.SettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public CharaTicketItemFilterDialog_SettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "FilterUnit", 0 },
				{ "FilterAttribute", 1 },
				{ "FilterAlreadyHaveChara", 2 },
				{ "FilterCostumes", 3 },
				{ "FilterType", 4 },
				{ "SortOrderByAsc", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterUnit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterAttribute"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterAlreadyHaveChara"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortOrderByAsc")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CharaTicketItemFilterDialog.SettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterUnit>().Serialize(ref bytes, num, value.FilterUnit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterAttribute>().Serialize(ref bytes, num, value.FilterAttribute, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave>().Serialize(ref bytes, num, value.FilterAlreadyHaveChara, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterCostumeType[]>().Serialize(ref bytes, num, value.FilterCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterType>().Serialize(ref bytes, num, value.FilterType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.SortOrderByAsc);
		}

		public global::Sekai.CharaTicketItemFilterDialog.SettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CharaTicketItemFilterDialog.SettingData settingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				settingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.CardList.FilterUnit filterUnit;
				global::Sekai.CardList.FilterAttribute filterAttribute;
				global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave filterAlreadyHaveChara;
				global::Sekai.CardList.FilterCostumeType[] filterCostumes;
				global::Sekai.CardList.FilterType filterType;
				bool sortOrderByAsc;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					filterUnit = global::Sekai.CardList.FilterUnit.All;
					filterAttribute = global::Sekai.CardList.FilterAttribute.All;
					filterAlreadyHaveChara = global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave.All;
					filterCostumes = null;
					filterType = global::Sekai.CardList.FilterType.All;
					sortOrderByAsc = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								sortOrderByAsc = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 4:
								filterType = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								filterCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterCostumeType[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								filterAlreadyHaveChara = formatterResolver.GetFormatterWithVerify<global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					filterAlreadyHaveChara = global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave.All;
					filterCostumes = null;
					filterType = global::Sekai.CardList.FilterType.All;
					sortOrderByAsc = false;
				}
				readSize = num7 - offset;
				settingData = new global::Sekai.CharaTicketItemFilterDialog.SettingData();
				settingData.FilterUnit = filterUnit;
				settingData.FilterAttribute = filterAttribute;
				settingData.FilterAlreadyHaveChara = filterAlreadyHaveChara;
				settingData.FilterCostumes = filterCostumes;
				settingData.FilterType = filterType;
				settingData.SortOrderByAsc = sortOrderByAsc;
			}
			return settingData;
		}
	}
}
