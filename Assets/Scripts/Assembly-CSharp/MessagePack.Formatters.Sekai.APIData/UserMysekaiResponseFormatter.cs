using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiPhenomenaSchedules", 0 },
				{ "isRefreshed", 1 },
				{ "isMysekaiGateRefreshed", 2 },
				{ "isExpireMysekaiSiteHousingPresetExtendSlot", 3 },
				{ "userMysekaiGateCharacterVisit", 4 },
				{ "mysekaiHousingCompetitionPendingNotifyReviewCount", 5 },
				{ "mysekaiHousingCompetitionUnreadBanInfoList", 6 },
				{ "newArrivalMysekaiHousingCompetitionBackNumberList", 7 },
				{ "updatedResources", 8 },
				{ "isEnabled", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isRefreshed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isMysekaiGateRefreshed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isExpireMysekaiSiteHousingPresetExtendSlot"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGateCharacterVisit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionPendingNotifyReviewCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionUnreadBanInfoList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("newArrivalMysekaiHousingCompetitionBackNumberList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEnabled")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule>>().Serialize(ref bytes, num, value.mysekaiPhenomenaSchedules, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isRefreshed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isMysekaiGateRefreshed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isExpireMysekaiSiteHousingPresetExtendSlot);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>().Serialize(ref bytes, num, value.userMysekaiGateCharacterVisit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiHousingCompetitionPendingNotifyReviewCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionBanInfo>>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionUnreadBanInfoList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumber>>().Serialize(ref bytes, num, value.newArrivalMysekaiHousingCompetitionBackNumberList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEnabled);
		}

		public global::Sekai.ApiData.UserMysekaiResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiResponse userMysekaiResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> mysekaiPhenomenaSchedules;
				bool isRefreshed;
				bool isMysekaiGateRefreshed;
				bool isExpireMysekaiSiteHousingPresetExtendSlot;
				global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse userMysekaiGateCharacterVisit;
				int mysekaiHousingCompetitionPendingNotifyReviewCount;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionBanInfo> mysekaiHousingCompetitionUnreadBanInfoList;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumber> newArrivalMysekaiHousingCompetitionBackNumberList;
				global::Sekai.SuiteUser updatedResources;
				bool isEnabled;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiPhenomenaSchedules = null;
					isRefreshed = false;
					isMysekaiGateRefreshed = false;
					isExpireMysekaiSiteHousingPresetExtendSlot = false;
					userMysekaiGateCharacterVisit = null;
					mysekaiHousingCompetitionPendingNotifyReviewCount = 0;
					mysekaiHousingCompetitionUnreadBanInfoList = null;
					newArrivalMysekaiHousingCompetitionBackNumberList = null;
					updatedResources = null;
					isEnabled = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								isEnabled = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								newArrivalMysekaiHousingCompetitionBackNumberList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumber>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								mysekaiHousingCompetitionUnreadBanInfoList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionBanInfo>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								mysekaiHousingCompetitionPendingNotifyReviewCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								userMysekaiGateCharacterVisit = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								isExpireMysekaiSiteHousingPresetExtendSlot = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								isMysekaiGateRefreshed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								isRefreshed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							default:
								mysekaiPhenomenaSchedules = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiPhenomenaSchedules = null;
					isRefreshed = false;
					isMysekaiGateRefreshed = false;
					isExpireMysekaiSiteHousingPresetExtendSlot = false;
					userMysekaiGateCharacterVisit = null;
					mysekaiHousingCompetitionPendingNotifyReviewCount = 0;
					mysekaiHousingCompetitionUnreadBanInfoList = null;
					newArrivalMysekaiHousingCompetitionBackNumberList = null;
					updatedResources = null;
					isEnabled = false;
				}
				readSize = num7 - offset;
				userMysekaiResponse = new global::Sekai.ApiData.UserMysekaiResponse();
				userMysekaiResponse.mysekaiPhenomenaSchedules = mysekaiPhenomenaSchedules;
				userMysekaiResponse.isRefreshed = isRefreshed;
				userMysekaiResponse.isMysekaiGateRefreshed = isMysekaiGateRefreshed;
				userMysekaiResponse.isExpireMysekaiSiteHousingPresetExtendSlot = isExpireMysekaiSiteHousingPresetExtendSlot;
				userMysekaiResponse.userMysekaiGateCharacterVisit = userMysekaiGateCharacterVisit;
				userMysekaiResponse.mysekaiHousingCompetitionPendingNotifyReviewCount = mysekaiHousingCompetitionPendingNotifyReviewCount;
				userMysekaiResponse.mysekaiHousingCompetitionUnreadBanInfoList = mysekaiHousingCompetitionUnreadBanInfoList;
				userMysekaiResponse.newArrivalMysekaiHousingCompetitionBackNumberList = newArrivalMysekaiHousingCompetitionBackNumberList;
				userMysekaiResponse.updatedResources = updatedResources;
				userMysekaiResponse.isEnabled = isEnabled;
			}
			return userMysekaiResponse;
		}
	}
}
