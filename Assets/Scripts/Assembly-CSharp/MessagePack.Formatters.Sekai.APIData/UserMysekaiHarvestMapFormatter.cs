using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHarvestMapFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHarvestMap>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHarvestMapFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteId", 0 },
				{ "userMysekaiSiteHarvestFixtures", 1 },
				{ "userMysekaiSiteHarvestResourceDrops", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHarvestFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHarvestResourceDrops")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHarvestMap value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>>().Serialize(ref bytes, num, value.userMysekaiSiteHarvestFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop>>().Serialize(ref bytes, num, value.userMysekaiSiteHarvestResourceDrops, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiHarvestMap Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHarvestMap = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiSiteId;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture> userMysekaiSiteHarvestFixtures;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> userMysekaiSiteHarvestResourceDrops;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiSiteId = 0;
					userMysekaiSiteHarvestFixtures = null;
					userMysekaiSiteHarvestResourceDrops = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0221;
									}
									mysekaiSiteId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
								else
								{
									userMysekaiSiteHarvestFixtures = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								userMysekaiSiteHarvestResourceDrops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0221:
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
					userMysekaiSiteHarvestFixtures = null;
					userMysekaiSiteHarvestResourceDrops = null;
				}
				readSize = num7 - offset;
				userMysekaiHarvestMap = new global::Sekai.ApiData.UserMysekaiHarvestMap();
				userMysekaiHarvestMap.mysekaiSiteId = mysekaiSiteId;
				userMysekaiHarvestMap.userMysekaiSiteHarvestFixtures = userMysekaiSiteHarvestFixtures;
				userMysekaiHarvestMap.userMysekaiSiteHarvestResourceDrops = userMysekaiSiteHarvestResourceDrops;
			}
			return userMysekaiHarvestMap;
		}
	}
}
