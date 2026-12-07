using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingCompetitionEntryResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingCompetitionEntryResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiHousingCompetitionSearchId", 0 },
				{ "userMysekaiSiteHousingLayouts", 1 },
				{ "userMysekaiPhotos", 2 },
				{ "userHonors", 3 },
				{ "userLiveMasterHonorMissions", 4 },
				{ "userBondsHonors", 5 },
				{ "userMysekaiMusicPlayFixtureSettings", 6 },
				{ "userMysekaiHousingCompetitionMysekaiGate", 7 },
				{ "mysekaiRank", 8 },
				{ "mysekaiSiteIds", 9 },
				{ "userName", 10 },
				{ "isReviewed", 11 },
				{ "updatedResources", 12 }
			};
			____stringByteKeys = new byte[13][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionSearchId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhotos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLiveMasterHonorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMusicPlayFixtureSettings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitionMysekaiGate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isReviewed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 13) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionSearchId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>>().Serialize(ref bytes, num, value.userMysekaiSiteHousingLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto>>().Serialize(ref bytes, num, value.userMysekaiPhotos, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Serialize(ref bytes, num, value.userHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserHonorMission>>().Serialize(ref bytes, num, value.userLiveMasterHonorMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Serialize(ref bytes, num, value.userBondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>>().Serialize(ref bytes, num, value.userMysekaiMusicPlayFixtureSettings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiHousingCompetitionMysekaiGate>().Serialize(ref bytes, num, value.userMysekaiHousingCompetitionMysekaiGate, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.mysekaiSiteIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isReviewed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse userMysekaiHousingCompetitionEntryResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingCompetitionEntryResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string mysekaiHousingCompetitionSearchId;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout> userMysekaiSiteHousingLayouts;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> userMysekaiPhotos;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userHonors;
				global::System.Collections.Generic.List<global::Sekai.UserHonorMission> userLiveMasterHonorMissions;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userBondsHonors;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> userMysekaiMusicPlayFixtureSettings;
				global::Sekai.ApiData.UserMysekaiHousingCompetitionMysekaiGate userMysekaiHousingCompetitionMysekaiGate;
				int mysekaiRank;
				global::System.Collections.Generic.List<int> mysekaiSiteIds;
				string userName;
				bool isReviewed;
				global::Sekai.SuiteUser updatedResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiHousingCompetitionSearchId = null;
					userMysekaiSiteHousingLayouts = null;
					userMysekaiPhotos = null;
					userHonors = null;
					userLiveMasterHonorMissions = null;
					userBondsHonors = null;
					userMysekaiMusicPlayFixtureSettings = null;
					userMysekaiHousingCompetitionMysekaiGate = null;
					mysekaiRank = 0;
					mysekaiSiteIds = null;
					userName = null;
					isReviewed = false;
					updatedResources = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 12u)
						{
							switch (value)
							{
							case 12:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								isReviewed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 10:
								userName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								mysekaiSiteIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								mysekaiRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								userMysekaiHousingCompetitionMysekaiGate = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiHousingCompetitionMysekaiGate>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								userMysekaiMusicPlayFixtureSettings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								userBondsHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								userLiveMasterHonorMissions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserHonorMission>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								userMysekaiPhotos = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userMysekaiSiteHousingLayouts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								mysekaiHousingCompetitionSearchId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiHousingCompetitionSearchId = null;
					userMysekaiSiteHousingLayouts = null;
					userMysekaiPhotos = null;
					userHonors = null;
					userLiveMasterHonorMissions = null;
					userBondsHonors = null;
					userMysekaiMusicPlayFixtureSettings = null;
					userMysekaiHousingCompetitionMysekaiGate = null;
					mysekaiRank = 0;
					mysekaiSiteIds = null;
					userName = null;
					isReviewed = false;
					updatedResources = null;
				}
				readSize = num7 - offset;
				userMysekaiHousingCompetitionEntryResponse = new global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse();
				userMysekaiHousingCompetitionEntryResponse.mysekaiHousingCompetitionSearchId = mysekaiHousingCompetitionSearchId;
				userMysekaiHousingCompetitionEntryResponse.userMysekaiSiteHousingLayouts = userMysekaiSiteHousingLayouts;
				userMysekaiHousingCompetitionEntryResponse.userMysekaiPhotos = userMysekaiPhotos;
				userMysekaiHousingCompetitionEntryResponse.userHonors = userHonors;
				userMysekaiHousingCompetitionEntryResponse.userLiveMasterHonorMissions = userLiveMasterHonorMissions;
				userMysekaiHousingCompetitionEntryResponse.userBondsHonors = userBondsHonors;
				userMysekaiHousingCompetitionEntryResponse.userMysekaiMusicPlayFixtureSettings = userMysekaiMusicPlayFixtureSettings;
				userMysekaiHousingCompetitionEntryResponse.userMysekaiHousingCompetitionMysekaiGate = userMysekaiHousingCompetitionMysekaiGate;
				userMysekaiHousingCompetitionEntryResponse.mysekaiRank = mysekaiRank;
				userMysekaiHousingCompetitionEntryResponse.mysekaiSiteIds = mysekaiSiteIds;
				userMysekaiHousingCompetitionEntryResponse.userName = userName;
				userMysekaiHousingCompetitionEntryResponse.isReviewed = isReviewed;
				userMysekaiHousingCompetitionEntryResponse.updatedResources = updatedResources;
			}
			return userMysekaiHousingCompetitionEntryResponse;
		}
	}
}
