using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiSiteHousingLayoutUnavailableZoneFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiSiteHousingLayoutUnavailableZoneFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiSiteLayoutId", 1 },
				{ "startX", 2 },
				{ "startY", 3 },
				{ "startZ", 4 },
				{ "width", 5 },
				{ "height", 6 },
				{ "depth", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLayoutId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startX"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startY"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startZ"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("width"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("height"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("depth")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteLayoutId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.startX);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.startY);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.startZ);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.width);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.height);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.depth);
		}

		public global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone masterMysekaiSiteHousingLayoutUnavailableZone;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiSiteHousingLayoutUnavailableZone = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiSiteLayoutId;
				int startX;
				int startY;
				int startZ;
				int width;
				int height;
				int depth;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					mysekaiSiteLayoutId = 0;
					startX = 0;
					startY = 0;
					startZ = 0;
					width = 0;
					height = 0;
					depth = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								depth = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 6:
								height = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								width = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								startZ = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								startY = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								startX = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								mysekaiSiteLayoutId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					id = 0;
					mysekaiSiteLayoutId = 0;
					startX = 0;
					startY = 0;
					startZ = 0;
					width = 0;
					height = 0;
					depth = 0;
				}
				readSize = num6 - offset;
				masterMysekaiSiteHousingLayoutUnavailableZone = new global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone();
				masterMysekaiSiteHousingLayoutUnavailableZone.id = id;
				masterMysekaiSiteHousingLayoutUnavailableZone.mysekaiSiteLayoutId = mysekaiSiteLayoutId;
				masterMysekaiSiteHousingLayoutUnavailableZone.startX = startX;
				masterMysekaiSiteHousingLayoutUnavailableZone.startY = startY;
				masterMysekaiSiteHousingLayoutUnavailableZone.startZ = startZ;
				masterMysekaiSiteHousingLayoutUnavailableZone.width = width;
				masterMysekaiSiteHousingLayoutUnavailableZone.height = height;
				masterMysekaiSiteHousingLayoutUnavailableZone.depth = depth;
			}
			return masterMysekaiSiteHousingLayoutUnavailableZone;
		}
	}
}
