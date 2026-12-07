using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserReceivedFriendInvitationCampaignMissionRewardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserReceivedFriendInvitationCampaignMissionReward>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserReceivedFriendInvitationCampaignMissionRewardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "guestUserId", 0 },
				{ "guestUserName", 1 },
				{ "units", 2 },
				{ "userResources", 3 },
				{ "enableSendFriendRequest", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("guestUserId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("guestUserName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("units"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("enableSendFriendRequest")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserReceivedFriendInvitationCampaignMissionReward value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.guestUserId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.guestUserName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.units, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.userResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.enableSendFriendRequest);
		}

		public global::Sekai.UserReceivedFriendInvitationCampaignMissionReward Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserReceivedFriendInvitationCampaignMissionReward userReceivedFriendInvitationCampaignMissionReward;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userReceivedFriendInvitationCampaignMissionReward = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long guestUserId;
				string guestUserName;
				string[] units;
				global::Sekai.UserResource[] userResources;
				bool enableSendFriendRequest;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					guestUserId = 0L;
					guestUserName = null;
					units = null;
					userResources = null;
					enableSendFriendRequest = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								enableSendFriendRequest = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
								userResources = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								units = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								guestUserName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								guestUserId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					guestUserId = 0L;
					guestUserName = null;
					units = null;
					userResources = null;
					enableSendFriendRequest = false;
				}
				readSize = num7 - offset;
				userReceivedFriendInvitationCampaignMissionReward = new global::Sekai.UserReceivedFriendInvitationCampaignMissionReward();
				userReceivedFriendInvitationCampaignMissionReward.guestUserId = guestUserId;
				userReceivedFriendInvitationCampaignMissionReward.guestUserName = guestUserName;
				userReceivedFriendInvitationCampaignMissionReward.units = units;
				userReceivedFriendInvitationCampaignMissionReward.userResources = userResources;
				userReceivedFriendInvitationCampaignMissionReward.enableSendFriendRequest = enableSendFriendRequest;
			}
			return userReceivedFriendInvitationCampaignMissionReward;
		}
	}
}
