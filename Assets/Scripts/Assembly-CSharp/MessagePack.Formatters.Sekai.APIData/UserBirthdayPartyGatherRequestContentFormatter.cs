using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserBirthdayPartyGatherRequestContentFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserBirthdayPartyGatherRequestContentFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "birthdayPartyId", 0 },
				{ "gatheredCount", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gatheredCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.birthdayPartyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gatheredCount);
		}

		public global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent userBirthdayPartyGatherRequestContent;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userBirthdayPartyGatherRequestContent = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int birthdayPartyId;
				int gatheredCount;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					birthdayPartyId = 0;
					gatheredCount = 0;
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
								gatheredCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
							else
							{
								birthdayPartyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					birthdayPartyId = 0;
					gatheredCount = 0;
				}
				readSize = num6 - offset;
				userBirthdayPartyGatherRequestContent = new global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent();
				userBirthdayPartyGatherRequestContent.birthdayPartyId = birthdayPartyId;
				userBirthdayPartyGatherRequestContent.gatheredCount = gatheredCount;
			}
			return userBirthdayPartyGatherRequestContent;
		}
	}
}
