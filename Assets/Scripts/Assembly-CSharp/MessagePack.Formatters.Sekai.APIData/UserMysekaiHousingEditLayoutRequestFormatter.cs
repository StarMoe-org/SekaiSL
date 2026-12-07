using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingEditLayoutRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingEditLayoutRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteId", 0 },
				{ "userMysekaiSiteHousingLayout", 1 },
				{ "mysekaiPhenomenaId", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingLayout"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit>().Serialize(ref bytes, num, value.userMysekaiSiteHousingLayout, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.mysekaiPhenomenaId, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest userMysekaiHousingEditLayoutRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingEditLayoutRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? mysekaiPhenomenaId;
				global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit userMysekaiSiteHousingLayout;
				int mysekaiSiteId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiPhenomenaId = null;
					userMysekaiSiteHousingLayout = null;
					mysekaiSiteId = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
										goto IL_022e;
									}
									mysekaiSiteId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								}
								else
								{
									userMysekaiSiteHousingLayout = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								}
							}
							else
							{
								mysekaiPhenomenaId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
						}
						IL_022e:
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					mysekaiPhenomenaId = null;
					userMysekaiSiteHousingLayout = null;
					mysekaiSiteId = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				userMysekaiHousingEditLayoutRequest = new global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest();
				userMysekaiHousingEditLayoutRequest.mysekaiSiteId = mysekaiSiteId;
				userMysekaiHousingEditLayoutRequest.userMysekaiSiteHousingLayout = userMysekaiSiteHousingLayout;
				userMysekaiHousingEditLayoutRequest.mysekaiPhenomenaId = mysekaiPhenomenaId;
			}
			return userMysekaiHousingEditLayoutRequest;
		}
	}
}
