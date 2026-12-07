using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserFriendFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserFriend>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserFriendFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "opponentUserId", 0 },
				{ "message", 1 },
				{ "friendStatus", 2 },
				{ "isFavorite", 3 },
				{ "requestExpiredAt", 4 },
				{ "approvedAt", 5 },
				{ "opponentUserFriendProfile", 6 },
				{ "userLoginStatus", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("opponentUserId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("message"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isFavorite"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requestExpiredAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("approvedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("opponentUserFriendProfile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLoginStatus")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserFriend value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.opponentUserId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.message, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.friendStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isFavorite);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.requestExpiredAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.approvedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendProfile>().Serialize(ref bytes, num, value.opponentUserFriendProfile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserLoginStatus>().Serialize(ref bytes, num, value.userLoginStatus, formatterResolver);
		}

		public global::Sekai.UserFriend Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserFriend userFriend;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userFriend = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long opponentUserId;
				string message;
				string friendStatus;
				bool isFavorite;
				long requestExpiredAt;
				long approvedAt;
				global::Sekai.UserFriendProfile opponentUserFriendProfile;
				global::Sekai.UserLoginStatus userLoginStatus;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					opponentUserId = 0L;
					message = null;
					friendStatus = null;
					isFavorite = false;
					requestExpiredAt = 0L;
					approvedAt = 0L;
					opponentUserFriendProfile = null;
					userLoginStatus = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								userLoginStatus = formatterResolver.GetFormatterWithVerify<global::Sekai.UserLoginStatus>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								opponentUserFriendProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								approvedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								requestExpiredAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								isFavorite = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								friendStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								message = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								opponentUserId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					opponentUserId = 0L;
					message = null;
					friendStatus = null;
					isFavorite = false;
					requestExpiredAt = 0L;
					approvedAt = 0L;
					opponentUserFriendProfile = null;
					userLoginStatus = null;
				}
				readSize = num7 - offset;
				userFriend = new global::Sekai.UserFriend();
				userFriend.opponentUserId = opponentUserId;
				userFriend.message = message;
				userFriend.friendStatus = friendStatus;
				userFriend.isFavorite = isFavorite;
				userFriend.requestExpiredAt = requestExpiredAt;
				userFriend.approvedAt = approvedAt;
				userFriend.opponentUserFriendProfile = opponentUserFriendProfile;
				userFriend.userLoginStatus = userLoginStatus;
			}
			return userFriend;
		}
	}
}
