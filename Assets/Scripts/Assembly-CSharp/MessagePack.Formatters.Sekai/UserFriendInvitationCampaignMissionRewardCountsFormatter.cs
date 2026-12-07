using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserFriendInvitationCampaignMissionRewardCountsFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserFriendInvitationCampaignMissionRewardCounts>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserFriendInvitationCampaignMissionRewardCountsFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "friendInvitationCampaignGroupId", 0 },
				{ "countGroupId", 1 },
				{ "count", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendInvitationCampaignGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("countGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("count")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserFriendInvitationCampaignMissionRewardCounts value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.friendInvitationCampaignGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.countGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.count);
		}

		public global::Sekai.UserFriendInvitationCampaignMissionRewardCounts Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserFriendInvitationCampaignMissionRewardCounts userFriendInvitationCampaignMissionRewardCounts;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userFriendInvitationCampaignMissionRewardCounts = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int friendInvitationCampaignGroupId;
				int countGroupId;
				int count;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					friendInvitationCampaignGroupId = 0;
					countGroupId = 0;
					count = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
										goto IL_01f6;
									}
									friendInvitationCampaignGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
								else
								{
									countGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								count = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01f6:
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
					friendInvitationCampaignGroupId = 0;
					countGroupId = 0;
					count = 0;
				}
				readSize = num6 - offset;
				userFriendInvitationCampaignMissionRewardCounts = new global::Sekai.UserFriendInvitationCampaignMissionRewardCounts();
				userFriendInvitationCampaignMissionRewardCounts.friendInvitationCampaignGroupId = friendInvitationCampaignGroupId;
				userFriendInvitationCampaignMissionRewardCounts.countGroupId = countGroupId;
				userFriendInvitationCampaignMissionRewardCounts.count = count;
			}
			return userFriendInvitationCampaignMissionRewardCounts;
		}
	}
}
