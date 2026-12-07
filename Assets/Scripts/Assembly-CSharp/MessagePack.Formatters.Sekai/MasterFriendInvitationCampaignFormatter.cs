using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterFriendInvitationCampaignFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterFriendInvitationCampaign>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterFriendInvitationCampaignFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "groupId", 1 },
				{ "title", 2 },
				{ "assetbundleName", 3 },
				{ "startAt", 4 },
				{ "progressEndAt", 5 },
				{ "receiveRewardEndAt", 6 },
				{ "closedAt", 7 },
				{ "missions", 8 },
				{ "informationId", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("progressEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("receiveRewardEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("closedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("missions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("informationId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterFriendInvitationCampaign value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.groupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.progressEndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.rewardReceiveEndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.closedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFriendInvitationCampaignMission[]>().Serialize(ref bytes, num, value.missions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.informationId);
		}

		public global::Sekai.MasterFriendInvitationCampaign Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterFriendInvitationCampaign masterFriendInvitationCampaign;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterFriendInvitationCampaign = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int groupId;
				string title;
				string assetbundleName;
				long startAt;
				long progressEndAt;
				long rewardReceiveEndAt;
				long closedAt;
				global::Sekai.MasterFriendInvitationCampaignMission[] missions;
				int informationId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					groupId = 0;
					title = null;
					assetbundleName = null;
					startAt = 0L;
					progressEndAt = 0L;
					rewardReceiveEndAt = 0L;
					closedAt = 0L;
					missions = null;
					informationId = 0;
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
								informationId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								missions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFriendInvitationCampaignMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								closedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 6:
								rewardReceiveEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								progressEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								groupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					groupId = 0;
					title = null;
					assetbundleName = null;
					startAt = 0L;
					progressEndAt = 0L;
					rewardReceiveEndAt = 0L;
					closedAt = 0L;
					missions = null;
					informationId = 0;
				}
				readSize = num7 - offset;
				masterFriendInvitationCampaign = new global::Sekai.MasterFriendInvitationCampaign();
				masterFriendInvitationCampaign.id = id;
				masterFriendInvitationCampaign.groupId = groupId;
				masterFriendInvitationCampaign.title = title;
				masterFriendInvitationCampaign.assetbundleName = assetbundleName;
				masterFriendInvitationCampaign.startAt = startAt;
				masterFriendInvitationCampaign.progressEndAt = progressEndAt;
				masterFriendInvitationCampaign.rewardReceiveEndAt = rewardReceiveEndAt;
				masterFriendInvitationCampaign.closedAt = closedAt;
				masterFriendInvitationCampaign.missions = missions;
				masterFriendInvitationCampaign.informationId = informationId;
			}
			return masterFriendInvitationCampaign;
		}
	}
}
