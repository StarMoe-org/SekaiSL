using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserEventArchiveCompleteReadRewardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserEventArchiveCompleteReadReward>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserEventArchiveCompleteReadRewardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "eventStoryId", 0 },
				{ "isDisplayEventArchiveCompleteReadProgress", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStoryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDisplayEventArchiveCompleteReadProgress")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserEventArchiveCompleteReadReward value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventStoryId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDisplayEventArchiveCompleteReadProgress);
		}

		public global::Sekai.UserEventArchiveCompleteReadReward Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserEventArchiveCompleteReadReward userEventArchiveCompleteReadReward;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userEventArchiveCompleteReadReward = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int eventStoryId;
				bool isDisplayEventArchiveCompleteReadProgress;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					eventStoryId = 0;
					isDisplayEventArchiveCompleteReadProgress = false;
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
							if (value != 0)
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
								if (value != 1)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
									goto IL_01be;
								}
								isDisplayEventArchiveCompleteReadProgress = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
							}
							else
							{
								eventStoryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01be:
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
						continue;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					eventStoryId = 0;
					isDisplayEventArchiveCompleteReadProgress = false;
				}
				readSize = num6 - offset;
				userEventArchiveCompleteReadReward = new global::Sekai.UserEventArchiveCompleteReadReward();
				userEventArchiveCompleteReadReward.eventStoryId = eventStoryId;
				userEventArchiveCompleteReadReward.isDisplayEventArchiveCompleteReadProgress = isDisplayEventArchiveCompleteReadProgress;
			}
			return userEventArchiveCompleteReadReward;
		}
	}
}
