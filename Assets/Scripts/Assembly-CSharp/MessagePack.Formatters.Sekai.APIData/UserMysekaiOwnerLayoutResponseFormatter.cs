using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiOwnerLayoutResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiOwnerLayoutResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiOwnerLayoutResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userMysekaiSiteHousingLayout", 0 },
				{ "userMysekaiPhotos", 1 },
				{ "userHonors", 2 },
				{ "userBondsHonors", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingLayout"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhotos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonors")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiOwnerLayoutResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>().Serialize(ref bytes, num, value.userMysekaiSiteHousingLayout, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto>>().Serialize(ref bytes, num, value.userMysekaiPhotos, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Serialize(ref bytes, num, value.userHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Serialize(ref bytes, num, value.userBondsHonors, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiOwnerLayoutResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiOwnerLayoutResponse userMysekaiOwnerLayoutResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiOwnerLayoutResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> userMysekaiPhotos;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userHonors;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userBondsHonors;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userMysekaiSiteHousingLayout = null;
					userMysekaiPhotos = null;
					userHonors = null;
					userBondsHonors = null;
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
								userBondsHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								userHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userMysekaiPhotos = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								userMysekaiSiteHousingLayout = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userMysekaiSiteHousingLayout = null;
					userMysekaiPhotos = null;
					userHonors = null;
					userBondsHonors = null;
				}
				readSize = num7 - offset;
				userMysekaiOwnerLayoutResponse = new global::Sekai.ApiData.UserMysekaiOwnerLayoutResponse();
				userMysekaiOwnerLayoutResponse.userMysekaiSiteHousingLayout = userMysekaiSiteHousingLayout;
				userMysekaiOwnerLayoutResponse.userMysekaiPhotos = userMysekaiPhotos;
				userMysekaiOwnerLayoutResponse.userHonors = userHonors;
				userMysekaiOwnerLayoutResponse.userBondsHonors = userBondsHonors;
			}
			return userMysekaiOwnerLayoutResponse;
		}
	}
}
