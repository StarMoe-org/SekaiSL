using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingExhibitionEntryResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingExhibitionEntryResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiHousingExhibitionId", 0 },
				{ "userMysekaiSiteHousingLayouts", 1 },
				{ "mysekaiHousingExhibitionMysekaiGate", 2 },
				{ "userMysekaiMusicPlayFixtureSettings", 3 },
				{ "mysekaiRank", 4 },
				{ "displayUserName", 5 },
				{ "updatedResources", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingExhibitionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingExhibitionMysekaiGate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMusicPlayFixtureSettings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayUserName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiHousingExhibitionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>>().Serialize(ref bytes, num, value.userMysekaiSiteHousingLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MysekaiHousingExhibitionMysekaiGate>().Serialize(ref bytes, num, value.mysekaiHousingExhibitionMysekaiGate, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>>().Serialize(ref bytes, num, value.userMysekaiMusicPlayFixtureSettings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.displayUserName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse userMysekaiHousingExhibitionEntryResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingExhibitionEntryResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiHousingExhibitionId;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout> userMysekaiSiteHousingLayouts;
				global::Sekai.ApiData.MysekaiHousingExhibitionMysekaiGate mysekaiHousingExhibitionMysekaiGate;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> userMysekaiMusicPlayFixtureSettings;
				int mysekaiRank;
				string displayUserName;
				global::Sekai.SuiteUser updatedResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiHousingExhibitionId = 0;
					userMysekaiSiteHousingLayouts = null;
					mysekaiHousingExhibitionMysekaiGate = null;
					userMysekaiMusicPlayFixtureSettings = null;
					mysekaiRank = 0;
					displayUserName = null;
					updatedResources = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								displayUserName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								mysekaiRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								userMysekaiMusicPlayFixtureSettings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiHousingExhibitionMysekaiGate = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MysekaiHousingExhibitionMysekaiGate>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userMysekaiSiteHousingLayouts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								mysekaiHousingExhibitionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiHousingExhibitionId = 0;
					userMysekaiSiteHousingLayouts = null;
					mysekaiHousingExhibitionMysekaiGate = null;
					userMysekaiMusicPlayFixtureSettings = null;
					mysekaiRank = 0;
					displayUserName = null;
					updatedResources = null;
				}
				readSize = num7 - offset;
				userMysekaiHousingExhibitionEntryResponse = new global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse();
				userMysekaiHousingExhibitionEntryResponse.mysekaiHousingExhibitionId = mysekaiHousingExhibitionId;
				userMysekaiHousingExhibitionEntryResponse.userMysekaiSiteHousingLayouts = userMysekaiSiteHousingLayouts;
				userMysekaiHousingExhibitionEntryResponse.mysekaiHousingExhibitionMysekaiGate = mysekaiHousingExhibitionMysekaiGate;
				userMysekaiHousingExhibitionEntryResponse.userMysekaiMusicPlayFixtureSettings = userMysekaiMusicPlayFixtureSettings;
				userMysekaiHousingExhibitionEntryResponse.mysekaiRank = mysekaiRank;
				userMysekaiHousingExhibitionEntryResponse.displayUserName = displayUserName;
				userMysekaiHousingExhibitionEntryResponse.updatedResources = updatedResources;
			}
			return userMysekaiHousingExhibitionEntryResponse;
		}
	}
}
