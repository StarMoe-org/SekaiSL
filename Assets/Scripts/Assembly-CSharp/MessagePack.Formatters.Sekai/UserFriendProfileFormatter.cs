using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserFriendProfileFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserFriendProfile>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserFriendProfileFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "name", 0 },
				{ "userProfile", 1 },
				{ "userProfileHonors", 2 },
				{ "userCard", 3 },
				{ "userHonorMissions", 4 },
				{ "userPlayerFrames", 5 },
				{ "isMysekaiOwnerAcceptVisitForFriend", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfileHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCard"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlayerFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isMysekaiOwnerAcceptVisitForFriend")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserFriendProfile value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Serialize(ref bytes, num, value.userProfile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Serialize(ref bytes, num, value.userProfileHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard>().Serialize(ref bytes, num, value.userCard, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Serialize(ref bytes, num, value.userHonorMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserPlayerFrame[]>().Serialize(ref bytes, num, value.userPlayerFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isMysekaiOwnerAcceptVisitForFriend);
		}

		public global::Sekai.UserFriendProfile Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserFriendProfile userFriendProfile;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userFriendProfile = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string name;
				global::Sekai.UserProfile userProfile;
				global::Sekai.UserProfileHonor[] userProfileHonors;
				global::Sekai.UserCard userCard;
				global::Sekai.UserHonorMission[] userHonorMissions;
				global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames;
				bool isMysekaiOwnerAcceptVisitForFriend;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					name = null;
					userProfile = null;
					userProfileHonors = null;
					userCard = null;
					userHonorMissions = null;
					userPlayerFrames = null;
					isMysekaiOwnerAcceptVisitForFriend = false;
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
								isMysekaiOwnerAcceptVisitForFriend = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 5:
								userPlayerFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserPlayerFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								userHonorMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userCard = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								userProfileHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					name = null;
					userProfile = null;
					userProfileHonors = null;
					userCard = null;
					userHonorMissions = null;
					userPlayerFrames = null;
					isMysekaiOwnerAcceptVisitForFriend = false;
				}
				readSize = num7 - offset;
				userFriendProfile = new global::Sekai.UserFriendProfile();
				userFriendProfile.name = name;
				userFriendProfile.userProfile = userProfile;
				userFriendProfile.userProfileHonors = userProfileHonors;
				userFriendProfile.userCard = userCard;
				userFriendProfile.userHonorMissions = userHonorMissions;
				userFriendProfile.userPlayerFrames = userPlayerFrames;
				userFriendProfile.isMysekaiOwnerAcceptVisitForFriend = isMysekaiOwnerAcceptVisitForFriend;
			}
			return userFriendProfile;
		}
	}
}
