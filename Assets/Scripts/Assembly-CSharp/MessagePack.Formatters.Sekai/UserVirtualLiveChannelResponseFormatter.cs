using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveChannelResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveChannelResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveChannelResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "virtualLiveChannel", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveChannel") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveChannelResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse>().Serialize(ref bytes, num2 + (num + offset), value.virtualLiveChannel, formatterResolver);
		}

		public global::Sekai.UserVirtualLiveChannelResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveChannelResponse userVirtualLiveChannelResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveChannelResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse virtualLiveChannel;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					virtualLiveChannel = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value) || value != 0)
						{
							num6 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3));
						}
						else
						{
							virtualLiveChannel = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							num6 = readSize;
						}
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
					virtualLiveChannel = null;
				}
				readSize = num7 - offset;
				userVirtualLiveChannelResponse = new global::Sekai.UserVirtualLiveChannelResponse();
				userVirtualLiveChannelResponse.virtualLiveChannel = virtualLiveChannel;
			}
			return userVirtualLiveChannelResponse;
		}
	}
}
