using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class StampLocalSettingFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StampLocalSetting>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public StampLocalSettingFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "ViewPage", 0 },
				{ "FilteringCharacterIds", 1 },
				{ "IsOtherChecked", 2 },
				{ "SortMode", 3 },
				{ "SortOrder", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ViewPage"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilteringCharacterIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsOtherChecked"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortMode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortOrder")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StampLocalSetting value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.StampUtility.StampViewPage>().Serialize(ref bytes, num, value.ViewPage, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.FilteringCharacterIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsOtherChecked);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.StampUtility.StampSortMode>().Serialize(ref bytes, num, value.SortMode, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Serialize(ref bytes, num, value.SortOrder, formatterResolver);
		}

		public global::Sekai.StampLocalSetting Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.StampLocalSetting stampLocalSetting;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				stampLocalSetting = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.StampUtility.StampViewPage viewPage;
				int[] filteringCharacterIds;
				global::Sekai.StampUtility.StampSortMode sortMode;
				global::Sekai.SortOrderBy sortOrder;
				bool isOtherChecked;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					viewPage = global::Sekai.StampUtility.StampViewPage.Character;
					filteringCharacterIds = null;
					sortMode = global::Sekai.StampUtility.StampSortMode.Default;
					sortOrder = global::Sekai.SortOrderBy.Asc;
					isOtherChecked = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								sortOrder = formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								sortMode = formatterResolver.GetFormatterWithVerify<global::Sekai.StampUtility.StampSortMode>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								isOtherChecked = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								filteringCharacterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								viewPage = formatterResolver.GetFormatterWithVerify<global::Sekai.StampUtility.StampViewPage>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					viewPage = global::Sekai.StampUtility.StampViewPage.Character;
					filteringCharacterIds = null;
					sortMode = global::Sekai.StampUtility.StampSortMode.Default;
					sortOrder = global::Sekai.SortOrderBy.Asc;
					isOtherChecked = false;
				}
				readSize = num7 - offset;
				stampLocalSetting = new global::Sekai.StampLocalSetting();
				stampLocalSetting.ViewPage = viewPage;
				stampLocalSetting.FilteringCharacterIds = filteringCharacterIds;
				stampLocalSetting.SortMode = sortMode;
				stampLocalSetting.SortOrder = sortOrder;
				stampLocalSetting.IsOtherChecked = isOtherChecked;
			}
			return stampLocalSetting;
		}
	}
}
