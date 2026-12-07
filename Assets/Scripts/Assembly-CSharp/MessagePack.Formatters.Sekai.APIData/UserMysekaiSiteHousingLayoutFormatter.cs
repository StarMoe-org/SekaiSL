using System;
using System.Collections.Generic;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiSiteHousingLayoutFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiSiteHousingLayoutFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteId", 0 },
				{ "mysekaiSiteHousingLayouts", 1 },
				{ "mysekaiFixtureSurfaceAppearances", 2 },
				{ "mysekaiPhenomenaId", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureSurfaceAppearances"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiSiteHousingLayout value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>>().Serialize(ref bytes, num, value.mysekaiSiteHousingLayouts, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>>().Serialize(ref bytes, num, value.mysekaiFixtureSurfaceAppearances, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiPhenomenaId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.UserMysekaiSiteHousingLayout Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiSiteHousingLayout = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiSiteId;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances;
				int mysekaiPhenomenaId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiSiteId = 0;
					mysekaiSiteHousingLayouts = null;
					mysekaiFixtureSurfaceAppearances = null;
					mysekaiPhenomenaId = 0;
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
								mysekaiPhenomenaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								mysekaiFixtureSurfaceAppearances = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiSiteHousingLayouts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiSiteHousingLayouts = null;
					mysekaiFixtureSurfaceAppearances = null;
					mysekaiPhenomenaId = 0;
				}
				readSize = num7 - offset;
				userMysekaiSiteHousingLayout = new global::Sekai.ApiData.UserMysekaiSiteHousingLayout();
				userMysekaiSiteHousingLayout.mysekaiSiteId = mysekaiSiteId;
				userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts = mysekaiSiteHousingLayouts;
				userMysekaiSiteHousingLayout.mysekaiFixtureSurfaceAppearances = mysekaiFixtureSurfaceAppearances;
				userMysekaiSiteHousingLayout.mysekaiPhenomenaId = mysekaiPhenomenaId;
				userMysekaiSiteHousingLayout.OnAfterDeserialize();
			}
			return userMysekaiSiteHousingLayout;
		}
	}
}
