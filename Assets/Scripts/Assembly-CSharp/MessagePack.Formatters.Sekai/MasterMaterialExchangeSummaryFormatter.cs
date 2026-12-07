using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterMaterialExchangeSummaryFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterMaterialExchangeSummary>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMaterialExchangeSummaryFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "startAt", 1 },
				{ "endAt", 2 },
				{ "materialExchanges", 3 },
				{ "name", 4 },
				{ "exchangeCategory", 5 },
				{ "assetbundleName", 6 },
				{ "seq", 7 },
				{ "materialExchangeType", 8 },
				{ "notificationRemainHour", 9 },
				{ "materialExchangeDisplayResourceGroupId", 10 },
				{ "materialExchangeDisplayResourceGroups", 11 },
				{ "materialExchangeFreebieGroupJson", 12 },
				{ "materialExchangeFreebies", 13 }
			};
			____stringByteKeys = new byte[14][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exchangeCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("notificationRemainHour"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeDisplayResourceGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeDisplayResourceGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeFreebieGroupJson"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeFreebies")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterMaterialExchangeSummary value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 14) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.Id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.StartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.EndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange>>().Serialize(ref bytes, num, value.MaterialExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.Name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ExchangeCategory, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.materialExchangeType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.notificationRemainHour);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.materialExchangeDisplayResourceGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
		}

		public global::Sekai.MasterMaterialExchangeSummary Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterMaterialExchangeSummary masterMaterialExchangeSummary;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMaterialExchangeSummary = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				long startAt;
				long endAt;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange> materialExchanges;
				string name;
				string exchangeCategory;
				string assetbundleName;
				int seq;
				string materialExchangeType;
				int notificationRemainHour;
				int materialExchangeDisplayResourceGroupId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					startAt = 0L;
					endAt = 0L;
					materialExchanges = null;
					name = null;
					exchangeCategory = null;
					assetbundleName = null;
					seq = 0;
					materialExchangeType = null;
					notificationRemainHour = 0;
					materialExchangeDisplayResourceGroupId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 13u)
						{
							switch (value)
							{
							case 13:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
								break;
							case 12:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
								break;
							case 11:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
								break;
							case 10:
								materialExchangeDisplayResourceGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								notificationRemainHour = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								materialExchangeType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								exchangeCategory = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								materialExchanges = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					startAt = 0L;
					endAt = 0L;
					materialExchanges = null;
					name = null;
					exchangeCategory = null;
					assetbundleName = null;
					seq = 0;
					materialExchangeType = null;
					notificationRemainHour = 0;
					materialExchangeDisplayResourceGroupId = 0;
				}
				readSize = num7 - offset;
				masterMaterialExchangeSummary = new global::Sekai.MasterMaterialExchangeSummary();
				masterMaterialExchangeSummary.Id = id;
				masterMaterialExchangeSummary.StartAt = startAt;
				masterMaterialExchangeSummary.EndAt = endAt;
				masterMaterialExchangeSummary.MaterialExchanges = materialExchanges;
				masterMaterialExchangeSummary.Name = name;
				masterMaterialExchangeSummary.ExchangeCategory = exchangeCategory;
				masterMaterialExchangeSummary.assetbundleName = assetbundleName;
				masterMaterialExchangeSummary.seq = seq;
				masterMaterialExchangeSummary.materialExchangeType = materialExchangeType;
				masterMaterialExchangeSummary.notificationRemainHour = notificationRemainHour;
				masterMaterialExchangeSummary.materialExchangeDisplayResourceGroupId = materialExchangeDisplayResourceGroupId;
			}
			return masterMaterialExchangeSummary;
		}
	}
}
