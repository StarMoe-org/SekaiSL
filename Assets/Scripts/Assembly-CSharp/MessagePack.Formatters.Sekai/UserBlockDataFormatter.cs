using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserBlockDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserBlockData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserBlockDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "opponentUserId", 0 },
				{ "blockStatus", 1 },
				{ "opponentUserFriendProfile", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("opponentUserId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("blockStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("opponentUserFriendProfile")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserBlockData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.opponentUserId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.blockStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendProfile>().Serialize(ref bytes, num, value.opponentUserFriendProfile, formatterResolver);
		}

		public global::Sekai.UserBlockData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserBlockData userBlockData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userBlockData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long opponentUserId;
				string blockStatus;
				global::Sekai.UserFriendProfile opponentUserFriendProfile;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					opponentUserId = 0L;
					blockStatus = null;
					opponentUserFriendProfile = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0225;
									}
									opponentUserId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								}
								else
								{
									blockStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								opponentUserFriendProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0225:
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
					blockStatus = null;
					opponentUserFriendProfile = null;
				}
				readSize = num7 - offset;
				userBlockData = new global::Sekai.UserBlockData();
				userBlockData.opponentUserId = opponentUserId;
				userBlockData.blockStatus = blockStatus;
				userBlockData.opponentUserFriendProfile = opponentUserFriendProfile;
			}
			return userBlockData;
		}
	}
}
