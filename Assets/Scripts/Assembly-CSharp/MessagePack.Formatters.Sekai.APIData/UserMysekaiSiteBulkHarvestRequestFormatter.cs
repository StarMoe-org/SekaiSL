using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiSiteBulkHarvestRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiSiteBulkHarvestRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteId", 0 },
				{ "mysekaiSiteBulkHarvestTargetIds", 1 },
				{ "targetMysekaiSiteHarvestFixtures", 2 },
				{ "gatherMysekaiSiteHarvestResourceDrops", 3 },
				{ "mysekaiStaminaUseds", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargetIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("targetMysekaiSiteHarvestFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gatherMysekaiSiteHarvestResourceDrops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminaUseds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.mysekaiSiteBulkHarvestTargetIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.BulkHarvestFixture>>().Serialize(ref bytes, num, value.targetMysekaiSiteHarvestFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop>>().Serialize(ref bytes, num, value.gatherMysekaiSiteHarvestResourceDrops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed>>().Serialize(ref bytes, num, value.mysekaiStaminaUseds, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest userMysekaiSiteBulkHarvestRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiSiteBulkHarvestRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiSiteId;
				global::System.Collections.Generic.List<int> mysekaiSiteBulkHarvestTargetIds;
				global::System.Collections.Generic.List<global::Sekai.ApiData.BulkHarvestFixture> targetMysekaiSiteHarvestFixtures;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop> gatherMysekaiSiteHarvestResourceDrops;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> mysekaiStaminaUseds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiSiteId = 0;
					mysekaiSiteBulkHarvestTargetIds = null;
					targetMysekaiSiteHarvestFixtures = null;
					gatherMysekaiSiteHarvestResourceDrops = null;
					mysekaiStaminaUseds = null;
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
								mysekaiStaminaUseds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								gatherMysekaiSiteHarvestResourceDrops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								targetMysekaiSiteHarvestFixtures = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.BulkHarvestFixture>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiSiteBulkHarvestTargetIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								mysekaiSiteId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiSiteId = 0;
					mysekaiSiteBulkHarvestTargetIds = null;
					targetMysekaiSiteHarvestFixtures = null;
					gatherMysekaiSiteHarvestResourceDrops = null;
					mysekaiStaminaUseds = null;
				}
				readSize = num7 - offset;
				userMysekaiSiteBulkHarvestRequest = new global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest();
				userMysekaiSiteBulkHarvestRequest.mysekaiSiteId = mysekaiSiteId;
				userMysekaiSiteBulkHarvestRequest.mysekaiSiteBulkHarvestTargetIds = mysekaiSiteBulkHarvestTargetIds;
				userMysekaiSiteBulkHarvestRequest.targetMysekaiSiteHarvestFixtures = targetMysekaiSiteHarvestFixtures;
				userMysekaiSiteBulkHarvestRequest.gatherMysekaiSiteHarvestResourceDrops = gatherMysekaiSiteHarvestResourceDrops;
				userMysekaiSiteBulkHarvestRequest.mysekaiStaminaUseds = mysekaiStaminaUseds;
			}
			return userMysekaiSiteBulkHarvestRequest;
		}
	}
}
