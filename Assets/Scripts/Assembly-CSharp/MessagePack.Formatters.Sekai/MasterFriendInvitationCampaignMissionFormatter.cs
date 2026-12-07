using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterFriendInvitationCampaignMissionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterFriendInvitationCampaignMission>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterFriendInvitationCampaignMissionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "missionType", 1 },
				{ "missionCategoryId", 2 },
				{ "name", 3 },
				{ "requirement", 4 },
				{ "reward", 5 },
				{ "friendInvitationGuestMissionType", 6 },
				{ "friendInvitationGuestMissionTypeId", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("missionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("missionCategoryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requirement"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("reward"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendInvitationGuestMissionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendInvitationGuestMissionTypeId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterFriendInvitationCampaignMission value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.missionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.missionCategoryId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requirement);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFriendInvitationCampaignMissionReward[]>().Serialize(ref bytes, num, value.reward, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.friendInvitationGuestMissionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.friendInvitationGuestMissionTypeId, formatterResolver);
		}

		public global::Sekai.MasterFriendInvitationCampaignMission Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterFriendInvitationCampaignMission masterFriendInvitationCampaignMission;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterFriendInvitationCampaignMission = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? friendInvitationGuestMissionTypeId;
				string friendInvitationGuestMissionType;
				global::Sekai.MasterFriendInvitationCampaignMissionReward[] reward;
				int requirement;
				string name;
				int missionCategoryId;
				string missionType;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					friendInvitationGuestMissionTypeId = null;
					friendInvitationGuestMissionType = null;
					reward = null;
					requirement = 0;
					name = null;
					missionCategoryId = 0;
					missionType = null;
					id = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								friendInvitationGuestMissionTypeId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								friendInvitationGuestMissionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								reward = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFriendInvitationCampaignMissionReward[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								requirement = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								missionCategoryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								missionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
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
					friendInvitationGuestMissionTypeId = null;
					friendInvitationGuestMissionType = null;
					reward = null;
					requirement = 0;
					name = null;
					missionCategoryId = 0;
					missionType = null;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterFriendInvitationCampaignMission = new global::Sekai.MasterFriendInvitationCampaignMission();
				masterFriendInvitationCampaignMission.id = id;
				masterFriendInvitationCampaignMission.missionType = missionType;
				masterFriendInvitationCampaignMission.missionCategoryId = missionCategoryId;
				masterFriendInvitationCampaignMission.name = name;
				masterFriendInvitationCampaignMission.requirement = requirement;
				masterFriendInvitationCampaignMission.reward = reward;
				masterFriendInvitationCampaignMission.friendInvitationGuestMissionType = friendInvitationGuestMissionType;
				masterFriendInvitationCampaignMission.friendInvitationGuestMissionTypeId = friendInvitationGuestMissionTypeId;
			}
			return masterFriendInvitationCampaignMission;
		}
	}
}
