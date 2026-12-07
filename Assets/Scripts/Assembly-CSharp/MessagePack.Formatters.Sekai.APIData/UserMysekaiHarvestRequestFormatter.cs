using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHarvestRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHarvestRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHarvestRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteId", 0 },
				{ "mysekaiSiteHarvestFixtureTarget", 1 },
				{ "mysekaiToolUsed", 2 },
				{ "mysekaiStaminaUseds", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestFixtureTarget"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiToolUsed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminaUseds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHarvestRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget>().Serialize(ref bytes, num, value.mysekaiSiteHarvestFixtureTarget, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MysekaiToolUsed>().Serialize(ref bytes, num, value.mysekaiToolUsed, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed>>().Serialize(ref bytes, num, value.mysekaiStaminaUseds, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiHarvestRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHarvestRequest userMysekaiHarvestRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHarvestRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiSiteId;
				global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget mysekaiSiteHarvestFixtureTarget;
				global::Sekai.ApiData.MysekaiToolUsed mysekaiToolUsed;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> mysekaiStaminaUseds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiSiteId = 0;
					mysekaiSiteHarvestFixtureTarget = null;
					mysekaiToolUsed = null;
					mysekaiStaminaUseds = null;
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
								mysekaiStaminaUseds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiToolUsed = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MysekaiToolUsed>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiSiteHarvestFixtureTarget = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiSiteHarvestFixtureTarget = null;
					mysekaiToolUsed = null;
					mysekaiStaminaUseds = null;
				}
				readSize = num7 - offset;
				userMysekaiHarvestRequest = new global::Sekai.ApiData.UserMysekaiHarvestRequest();
				userMysekaiHarvestRequest.mysekaiSiteId = mysekaiSiteId;
				userMysekaiHarvestRequest.mysekaiSiteHarvestFixtureTarget = mysekaiSiteHarvestFixtureTarget;
				userMysekaiHarvestRequest.mysekaiToolUsed = mysekaiToolUsed;
				userMysekaiHarvestRequest.mysekaiStaminaUseds = mysekaiStaminaUseds;
			}
			return userMysekaiHarvestRequest;
		}
	}
}
