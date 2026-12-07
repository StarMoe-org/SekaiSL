using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserHomeRefreshResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserHomeRefreshResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserHomeRefreshResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "userConvertedGachaCeilItems", 1 },
				{ "userReceivedEventMissionRewards", 2 },
				{ "userReceivedFriendInvitationCampaignMissionRewards", 3 },
				{ "userLoginBonuses", 4 },
				{ "newPendingUserFriends", 5 },
				{ "receivableRewardStreamingVirtualLiveSchedules", 6 },
				{ "userReportThanksMessage", 7 },
				{ "userObtainedMaterialAutoExchangeMusicVocals", 8 },
				{ "shouldReflectWebPayment", 9 },
				{ "receivableUnprocessedSerialCodeCampaignIds", 10 },
				{ "displayableOfflineEventIds", 11 },
				{ "userCustomMusicScorePublishedBanInfos", 12 },
				{ "userConvertedVirtualLiveTotalCheerPointSurplusRewards", 13 }
			};
			____stringByteKeys = new byte[14][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userConvertedGachaCeilItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userReceivedEventMissionRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userReceivedFriendInvitationCampaignMissionRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLoginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("newPendingUserFriends"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("receivableRewardStreamingVirtualLiveSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userReportThanksMessage"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userObtainedMaterialAutoExchangeMusicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shouldReflectWebPayment"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("receivableUnprocessedSerialCodeCampaignIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayableOfflineEventIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScorePublishedBanInfos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userConvertedVirtualLiveTotalCheerPointSurplusRewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserHomeRefreshResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 14) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserConvertedGachaCeilItem[]>().Serialize(ref bytes, num, value.userConvertedGachaCeilItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserReceivedEventMissionReward[]>().Serialize(ref bytes, num, value.userReceivedEventMissionRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserReceivedFriendInvitationCampaignMissionReward[]>().Serialize(ref bytes, num, value.userReceivedFriendInvitationCampaignMissionRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserLoginBonus[]>().Serialize(ref bytes, num, value.userLoginBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriend[]>().Serialize(ref bytes, num, value.newPendingUserFriends, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveScheduleStatus[]>().Serialize(ref bytes, num, value.receivableRewardStreamingVirtualLiveSchedules, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userReportThanksMessage, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserObtainedMaterialAutoExchangeMusicVocal[]>().Serialize(ref bytes, num, value.userObtainedMaterialAutoExchangeMusicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.shouldReflectWebPayment);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.receivableUnprocessedSerialCodeCampaignIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.displayableOfflineEventIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserCustomMusicScorePublishedBanInfo[]>().Serialize(ref bytes, num, value.userCustomMusicScorePublishedBanInfos, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward[]>().Serialize(ref bytes, num, value.userConvertedVirtualLiveTotalCheerPointSurplusRewards, formatterResolver);
		}

		public global::Sekai.UserHomeRefreshResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserHomeRefreshResponse userHomeRefreshResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userHomeRefreshResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				global::Sekai.UserConvertedGachaCeilItem[] userConvertedGachaCeilItems;
				global::Sekai.UserReceivedEventMissionReward[] userReceivedEventMissionRewards;
				global::Sekai.UserReceivedFriendInvitationCampaignMissionReward[] userReceivedFriendInvitationCampaignMissionRewards;
				global::Sekai.UserLoginBonus[] userLoginBonuses;
				global::Sekai.UserFriend[] newPendingUserFriends;
				global::Sekai.UserVirtualLiveScheduleStatus[] receivableRewardStreamingVirtualLiveSchedules;
				string userReportThanksMessage;
				global::Sekai.UserObtainedMaterialAutoExchangeMusicVocal[] userObtainedMaterialAutoExchangeMusicVocals;
				bool shouldReflectWebPayment;
				int[] receivableUnprocessedSerialCodeCampaignIds;
				int[] displayableOfflineEventIds;
				global::Sekai.ApiData.UserCustomMusicScorePublishedBanInfo[] userCustomMusicScorePublishedBanInfos;
				global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward[] userConvertedVirtualLiveTotalCheerPointSurplusRewards;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
					userConvertedGachaCeilItems = null;
					userReceivedEventMissionRewards = null;
					userReceivedFriendInvitationCampaignMissionRewards = null;
					userLoginBonuses = null;
					newPendingUserFriends = null;
					receivableRewardStreamingVirtualLiveSchedules = null;
					userReportThanksMessage = null;
					userObtainedMaterialAutoExchangeMusicVocals = null;
					shouldReflectWebPayment = false;
					receivableUnprocessedSerialCodeCampaignIds = null;
					displayableOfflineEventIds = null;
					userCustomMusicScorePublishedBanInfos = null;
					userConvertedVirtualLiveTotalCheerPointSurplusRewards = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 13u)
						{
							switch (value)
							{
							case 13:
								userConvertedVirtualLiveTotalCheerPointSurplusRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								userCustomMusicScorePublishedBanInfos = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserCustomMusicScorePublishedBanInfo[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								displayableOfflineEventIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								receivableUnprocessedSerialCodeCampaignIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								shouldReflectWebPayment = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								userObtainedMaterialAutoExchangeMusicVocals = formatterResolver.GetFormatterWithVerify<global::Sekai.UserObtainedMaterialAutoExchangeMusicVocal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								userReportThanksMessage = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								receivableRewardStreamingVirtualLiveSchedules = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveScheduleStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								newPendingUserFriends = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriend[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								userLoginBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserLoginBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userReceivedFriendInvitationCampaignMissionRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserReceivedFriendInvitationCampaignMissionReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								userReceivedEventMissionRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserReceivedEventMissionReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userConvertedGachaCeilItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserConvertedGachaCeilItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					updatedResources = null;
					userConvertedGachaCeilItems = null;
					userReceivedEventMissionRewards = null;
					userReceivedFriendInvitationCampaignMissionRewards = null;
					userLoginBonuses = null;
					newPendingUserFriends = null;
					receivableRewardStreamingVirtualLiveSchedules = null;
					userReportThanksMessage = null;
					userObtainedMaterialAutoExchangeMusicVocals = null;
					shouldReflectWebPayment = false;
					receivableUnprocessedSerialCodeCampaignIds = null;
					displayableOfflineEventIds = null;
					userCustomMusicScorePublishedBanInfos = null;
					userConvertedVirtualLiveTotalCheerPointSurplusRewards = null;
				}
				readSize = num7 - offset;
				userHomeRefreshResponse = new global::Sekai.UserHomeRefreshResponse();
				userHomeRefreshResponse.updatedResources = updatedResources;
				userHomeRefreshResponse.userConvertedGachaCeilItems = userConvertedGachaCeilItems;
				userHomeRefreshResponse.userReceivedEventMissionRewards = userReceivedEventMissionRewards;
				userHomeRefreshResponse.userReceivedFriendInvitationCampaignMissionRewards = userReceivedFriendInvitationCampaignMissionRewards;
				userHomeRefreshResponse.userLoginBonuses = userLoginBonuses;
				userHomeRefreshResponse.newPendingUserFriends = newPendingUserFriends;
				userHomeRefreshResponse.receivableRewardStreamingVirtualLiveSchedules = receivableRewardStreamingVirtualLiveSchedules;
				userHomeRefreshResponse.userReportThanksMessage = userReportThanksMessage;
				userHomeRefreshResponse.userObtainedMaterialAutoExchangeMusicVocals = userObtainedMaterialAutoExchangeMusicVocals;
				userHomeRefreshResponse.shouldReflectWebPayment = shouldReflectWebPayment;
				userHomeRefreshResponse.receivableUnprocessedSerialCodeCampaignIds = receivableUnprocessedSerialCodeCampaignIds;
				userHomeRefreshResponse.displayableOfflineEventIds = displayableOfflineEventIds;
				userHomeRefreshResponse.userCustomMusicScorePublishedBanInfos = userCustomMusicScorePublishedBanInfos;
				userHomeRefreshResponse.userConvertedVirtualLiveTotalCheerPointSurplusRewards = userConvertedVirtualLiveTotalCheerPointSurplusRewards;
			}
			return userHomeRefreshResponse;
		}
	}
}
