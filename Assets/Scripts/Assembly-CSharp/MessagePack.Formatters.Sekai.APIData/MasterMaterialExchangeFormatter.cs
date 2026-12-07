using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMaterialExchangeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMaterialExchange>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMaterialExchangeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "materialExchangeSummaryId", 1 },
				{ "seq", 2 },
				{ "displayName", 3 },
				{ "isDisplayQuantity", 4 },
				{ "thumbnailAssetbundleName", 5 },
				{ "resourceBoxId", 6 },
				{ "refreshCycle", 7 },
				{ "exchangeLimit", 8 },
				{ "startAt", 9 },
				{ "endAt", 10 },
				{ "costs", 11 },
				{ "materialExchangeRelationParents", 12 }
			};
			____stringByteKeys = new byte[13][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeSummaryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDisplayQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnailAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("refreshCycle"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exchangeLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeRelationParents")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMaterialExchange value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 13) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.materialExchangeSummaryId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.displayName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDisplayQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnailAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.refreshCycle, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.exchangeLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost>>().Serialize(ref bytes, num, value.costs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationParent>>().Serialize(ref bytes, num, value.materialExchangeRelationParents, formatterResolver);
		}

		public global::Sekai.ApiData.MasterMaterialExchange Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMaterialExchange masterMaterialExchange;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMaterialExchange = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int materialExchangeSummaryId;
				int seq;
				string displayName;
				bool isDisplayQuantity;
				string thumbnailAssetbundleName;
				int resourceBoxId;
				string refreshCycle;
				int exchangeLimit;
				long startAt;
				long endAt;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost> costs;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationParent> materialExchangeRelationParents;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					materialExchangeSummaryId = 0;
					seq = 0;
					displayName = null;
					isDisplayQuantity = false;
					thumbnailAssetbundleName = null;
					resourceBoxId = 0;
					refreshCycle = null;
					exchangeLimit = 0;
					startAt = 0L;
					endAt = 0L;
					costs = null;
					materialExchangeRelationParents = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 12u)
						{
							switch (value)
							{
							case 12:
								materialExchangeRelationParents = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationParent>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								costs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 9:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 8:
								exchangeLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								refreshCycle = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								thumbnailAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								isDisplayQuantity = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
								displayName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								materialExchangeSummaryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					materialExchangeSummaryId = 0;
					seq = 0;
					displayName = null;
					isDisplayQuantity = false;
					thumbnailAssetbundleName = null;
					resourceBoxId = 0;
					refreshCycle = null;
					exchangeLimit = 0;
					startAt = 0L;
					endAt = 0L;
					costs = null;
					materialExchangeRelationParents = null;
				}
				readSize = num7 - offset;
				masterMaterialExchange = new global::Sekai.ApiData.MasterMaterialExchange();
				masterMaterialExchange.id = id;
				masterMaterialExchange.materialExchangeSummaryId = materialExchangeSummaryId;
				masterMaterialExchange.seq = seq;
				masterMaterialExchange.displayName = displayName;
				masterMaterialExchange.isDisplayQuantity = isDisplayQuantity;
				masterMaterialExchange.thumbnailAssetbundleName = thumbnailAssetbundleName;
				masterMaterialExchange.resourceBoxId = resourceBoxId;
				masterMaterialExchange.refreshCycle = refreshCycle;
				masterMaterialExchange.exchangeLimit = exchangeLimit;
				masterMaterialExchange.startAt = startAt;
				masterMaterialExchange.endAt = endAt;
				masterMaterialExchange.costs = costs;
				masterMaterialExchange.materialExchangeRelationParents = materialExchangeRelationParents;
			}
			return masterMaterialExchange;
		}
	}
}
