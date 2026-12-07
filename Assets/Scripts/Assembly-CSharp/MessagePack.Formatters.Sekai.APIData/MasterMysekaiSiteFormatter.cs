using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiSiteFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiSite>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiSiteFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiSiteType", 1 },
				{ "mysekaiSiteCategory", 2 },
				{ "assetbundleName", 3 },
				{ "name", 4 },
				{ "positionX", 5 },
				{ "positionY", 6 },
				{ "positionZ", 7 },
				{ "isBase", 8 },
				{ "isEnabledForMulti", 9 },
				{ "presetGroupId", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionX"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionY"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionZ"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isBase"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEnabledForMulti"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("presetGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiSite value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiSiteType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiSiteCategory, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionX);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionY);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionZ);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isBase);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEnabledForMulti);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.presetGroupId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiSite Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiSite = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string mysekaiSiteType;
				string mysekaiSiteCategory;
				string assetbundleName;
				string name;
				int positionX;
				int positionY;
				int positionZ;
				bool isBase;
				bool isEnabledForMulti;
				int presetGroupId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiSiteType = null;
					mysekaiSiteCategory = null;
					assetbundleName = null;
					name = null;
					positionX = 0;
					positionY = 0;
					positionZ = 0;
					isBase = false;
					isEnabledForMulti = false;
					presetGroupId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								presetGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								isEnabledForMulti = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								isBase = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 7:
								positionZ = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								positionY = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								positionX = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiSiteCategory = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiSiteType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiSiteType = null;
					mysekaiSiteCategory = null;
					assetbundleName = null;
					name = null;
					positionX = 0;
					positionY = 0;
					positionZ = 0;
					isBase = false;
					isEnabledForMulti = false;
					presetGroupId = 0;
				}
				readSize = num7 - offset;
				masterMysekaiSite = new global::Sekai.ApiData.MasterMysekaiSite();
				masterMysekaiSite.id = id;
				masterMysekaiSite.mysekaiSiteType = mysekaiSiteType;
				masterMysekaiSite.mysekaiSiteCategory = mysekaiSiteCategory;
				masterMysekaiSite.assetbundleName = assetbundleName;
				masterMysekaiSite.name = name;
				masterMysekaiSite.positionX = positionX;
				masterMysekaiSite.positionY = positionY;
				masterMysekaiSite.positionZ = positionZ;
				masterMysekaiSite.isBase = isBase;
				masterMysekaiSite.isEnabledForMulti = isEnabledForMulti;
				masterMysekaiSite.presetGroupId = presetGroupId;
				masterMysekaiSite.OnAfterDeserialize();
			}
			return masterMysekaiSite;
		}
	}
}
