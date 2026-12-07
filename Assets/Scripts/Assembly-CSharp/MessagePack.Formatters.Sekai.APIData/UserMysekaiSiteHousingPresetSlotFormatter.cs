using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiSiteHousingPresetSlotFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiSiteHousingPresetSlotFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteHousingPresetGroupId", 0 },
				{ "slotNo", 1 },
				{ "name", 2 },
				{ "mysekaiSiteHousingLayouts", 3 },
				{ "mysekaiFixtureSurfaceAppearances", 4 },
				{ "mysekaiPhenomenaId", 5 },
				{ "mysekaiGateSkinId", 6 },
				{ "thumbnailPath", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPresetGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("slotNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureSurfaceAppearances"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateSkinId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnailPath")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteHousingPresetGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.slotNo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>>().Serialize(ref bytes, num, value.mysekaiSiteHousingLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>>().Serialize(ref bytes, num, value.mysekaiFixtureSurfaceAppearances, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiPhenomenaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGateSkinId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnailPath, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiSiteHousingPresetSlot = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiSiteHousingPresetGroupId;
				int slotNo;
				string name;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances;
				int mysekaiPhenomenaId;
				int mysekaiGateSkinId;
				string thumbnailPath;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiSiteHousingPresetGroupId = 0;
					slotNo = 0;
					name = null;
					mysekaiSiteHousingLayouts = null;
					mysekaiFixtureSurfaceAppearances = null;
					mysekaiPhenomenaId = 0;
					mysekaiGateSkinId = 0;
					thumbnailPath = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								thumbnailPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								mysekaiGateSkinId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								mysekaiPhenomenaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								mysekaiFixtureSurfaceAppearances = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								mysekaiSiteHousingLayouts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								slotNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								mysekaiSiteHousingPresetGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiSiteHousingPresetGroupId = 0;
					slotNo = 0;
					name = null;
					mysekaiSiteHousingLayouts = null;
					mysekaiFixtureSurfaceAppearances = null;
					mysekaiPhenomenaId = 0;
					mysekaiGateSkinId = 0;
					thumbnailPath = null;
				}
				readSize = num7 - offset;
				userMysekaiSiteHousingPresetSlot = new global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot();
				userMysekaiSiteHousingPresetSlot.mysekaiSiteHousingPresetGroupId = mysekaiSiteHousingPresetGroupId;
				userMysekaiSiteHousingPresetSlot.slotNo = slotNo;
				userMysekaiSiteHousingPresetSlot.name = name;
				userMysekaiSiteHousingPresetSlot.mysekaiSiteHousingLayouts = mysekaiSiteHousingLayouts;
				userMysekaiSiteHousingPresetSlot.mysekaiFixtureSurfaceAppearances = mysekaiFixtureSurfaceAppearances;
				userMysekaiSiteHousingPresetSlot.mysekaiPhenomenaId = mysekaiPhenomenaId;
				userMysekaiSiteHousingPresetSlot.mysekaiGateSkinId = mysekaiGateSkinId;
				userMysekaiSiteHousingPresetSlot.thumbnailPath = thumbnailPath;
			}
			return userMysekaiSiteHousingPresetSlot;
		}
	}
}
