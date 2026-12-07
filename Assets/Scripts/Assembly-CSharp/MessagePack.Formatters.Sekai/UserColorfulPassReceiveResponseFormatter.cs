using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserColorfulPassReceiveResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserColorfulPassReceiveResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserColorfulPassReceiveResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userColorfulPass", 0 },
				{ "userColorfulPassV2", 1 },
				{ "userOfflineEvents", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userColorfulPass"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userColorfulPassV2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userOfflineEvents")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserColorfulPassReceiveResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserColorfulPass>().Serialize(ref bytes, num, value.userColorfulPass, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserColorfulPassV2>().Serialize(ref bytes, num, value.userColorfulPassV2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserOfflineEvent[]>().Serialize(ref bytes, num, value.userOfflineEvents, formatterResolver);
		}

		public global::Sekai.UserColorfulPassReceiveResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserColorfulPassReceiveResponse userColorfulPassReceiveResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userColorfulPassReceiveResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserColorfulPass userColorfulPass;
				global::Sekai.UserColorfulPassV2 userColorfulPassV;
				global::Sekai.UserOfflineEvent[] userOfflineEvents;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userColorfulPass = null;
					userColorfulPassV = null;
					userOfflineEvents = null;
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
										goto IL_0232;
									}
									userColorfulPass = formatterResolver.GetFormatterWithVerify<global::Sekai.UserColorfulPass>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									userColorfulPassV = formatterResolver.GetFormatterWithVerify<global::Sekai.UserColorfulPassV2>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								userOfflineEvents = formatterResolver.GetFormatterWithVerify<global::Sekai.UserOfflineEvent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0232:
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
					userColorfulPass = null;
					userColorfulPassV = null;
					userOfflineEvents = null;
				}
				readSize = num7 - offset;
				userColorfulPassReceiveResponse = new global::Sekai.UserColorfulPassReceiveResponse();
				userColorfulPassReceiveResponse.userColorfulPass = userColorfulPass;
				userColorfulPassReceiveResponse.userColorfulPassV2 = userColorfulPassV;
				userColorfulPassReceiveResponse.userOfflineEvents = userOfflineEvents;
			}
			return userColorfulPassReceiveResponse;
		}
	}
}
