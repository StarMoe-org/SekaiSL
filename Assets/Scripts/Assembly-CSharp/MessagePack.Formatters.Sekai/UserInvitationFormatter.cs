using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserInvitationFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserInvitation>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserInvitationFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "invitationId", 0 },
				{ "invitationType", 1 },
				{ "roomId", 2 },
				{ "value", 3 },
				{ "invitedAt", 4 },
				{ "userFriendProfile", 5 },
				{ "userHonorMissions", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("invitationId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("invitationType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("roomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("value"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("invitedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFriendProfile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorMissions")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserInvitation value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.invitationId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.invitationType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.roomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.value, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.invitedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendProfile>().Serialize(ref bytes, num, value.userFriendProfile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Serialize(ref bytes, num, value.userHonorMissions, formatterResolver);
		}

		public global::Sekai.UserInvitation Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserInvitation userInvitation;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userInvitation = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string invitationId;
				string invitationType;
				string roomId;
				string value;
				long invitedAt;
				global::Sekai.UserFriendProfile userFriendProfile;
				global::Sekai.UserHonorMission[] userHonorMissions;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					invitationId = null;
					invitationType = null;
					roomId = null;
					value = null;
					invitedAt = 0L;
					userFriendProfile = null;
					userHonorMissions = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value2) && (uint)value2 <= 6u)
						{
							switch (value2)
							{
							case 6:
								userHonorMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								userFriendProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								invitedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								value = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								roomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								invitationType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								invitationId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					invitationId = null;
					invitationType = null;
					roomId = null;
					value = null;
					invitedAt = 0L;
					userFriendProfile = null;
					userHonorMissions = null;
				}
				readSize = num7 - offset;
				userInvitation = new global::Sekai.UserInvitation();
				userInvitation.invitationId = invitationId;
				userInvitation.invitationType = invitationType;
				userInvitation.roomId = roomId;
				userInvitation.value = value;
				userInvitation.invitedAt = invitedAt;
				userInvitation.userFriendProfile = userFriendProfile;
				userInvitation.userHonorMissions = userHonorMissions;
			}
			return userInvitation;
		}
	}
}
