using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiRoomEntryResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiRoomEntryResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiRoomEntryResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userMysekaiSiteHousingLayouts", 0 },
				{ "userMysekaiPhotos", 1 },
				{ "userHonors", 2 },
				{ "userBondsHonors", 3 },
				{ "userMysekaiMusicPlayFixtureSettings", 4 },
				{ "userMysekaiGate", 5 },
				{ "mysekaiRank", 6 },
				{ "userName", 7 },
				{ "updatedResources", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhotos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMusicPlayFixtureSettings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiRoomEntryResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>>().Serialize(ref bytes, num, value.userMysekaiSiteHousingLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto>>().Serialize(ref bytes, num, value.userMysekaiPhotos, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Serialize(ref bytes, num, value.userHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Serialize(ref bytes, num, value.userBondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>>().Serialize(ref bytes, num, value.userMysekaiMusicPlayFixtureSettings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGate>().Serialize(ref bytes, num, value.userMysekaiGate, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiRoomEntryResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiRoomEntryResponse userMysekaiRoomEntryResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiRoomEntryResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout> userMysekaiSiteHousingLayouts;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> userMysekaiPhotos;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userHonors;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userBondsHonors;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> userMysekaiMusicPlayFixtureSettings;
				global::Sekai.ApiData.UserMysekaiGate userMysekaiGate;
				int mysekaiRank;
				string userName;
				global::Sekai.SuiteUser updatedResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userMysekaiSiteHousingLayouts = null;
					userMysekaiPhotos = null;
					userHonors = null;
					userBondsHonors = null;
					userMysekaiMusicPlayFixtureSettings = null;
					userMysekaiGate = null;
					mysekaiRank = 0;
					userName = null;
					updatedResources = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								userName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								mysekaiRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								userMysekaiGate = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGate>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								userMysekaiMusicPlayFixtureSettings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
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
								userMysekaiSiteHousingLayouts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userMysekaiSiteHousingLayouts = null;
					userMysekaiPhotos = null;
					userHonors = null;
					userBondsHonors = null;
					userMysekaiMusicPlayFixtureSettings = null;
					userMysekaiGate = null;
					mysekaiRank = 0;
					userName = null;
					updatedResources = null;
				}
				readSize = num7 - offset;
				userMysekaiRoomEntryResponse = new global::Sekai.ApiData.UserMysekaiRoomEntryResponse();
				userMysekaiRoomEntryResponse.userMysekaiSiteHousingLayouts = userMysekaiSiteHousingLayouts;
				userMysekaiRoomEntryResponse.userMysekaiPhotos = userMysekaiPhotos;
				userMysekaiRoomEntryResponse.userHonors = userHonors;
				userMysekaiRoomEntryResponse.userBondsHonors = userBondsHonors;
				userMysekaiRoomEntryResponse.userMysekaiMusicPlayFixtureSettings = userMysekaiMusicPlayFixtureSettings;
				userMysekaiRoomEntryResponse.userMysekaiGate = userMysekaiGate;
				userMysekaiRoomEntryResponse.mysekaiRank = mysekaiRank;
				userMysekaiRoomEntryResponse.userName = userName;
				userMysekaiRoomEntryResponse.updatedResources = updatedResources;
			}
			return userMysekaiRoomEntryResponse;
		}
	}
}
