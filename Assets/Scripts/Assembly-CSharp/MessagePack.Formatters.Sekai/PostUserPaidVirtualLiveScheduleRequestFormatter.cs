using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class PostUserPaidVirtualLiveScheduleRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PostUserPaidVirtualLiveScheduleRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PostUserPaidVirtualLiveScheduleRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "streamingLiveChapterId", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveChapterId") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PostUserPaidVirtualLiveScheduleRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num2 + (num + offset), value.streamingLiveChapterId, formatterResolver);
		}

		public global::Sekai.PostUserPaidVirtualLiveScheduleRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.PostUserPaidVirtualLiveScheduleRequest postUserPaidVirtualLiveScheduleRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				postUserPaidVirtualLiveScheduleRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? streamingLiveChapterId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					streamingLiveChapterId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value) || value != 0)
						{
							num7 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5));
						}
						else
						{
							streamingLiveChapterId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							num7 = readSize;
						}
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					streamingLiveChapterId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				postUserPaidVirtualLiveScheduleRequest = new global::Sekai.PostUserPaidVirtualLiveScheduleRequest();
				postUserPaidVirtualLiveScheduleRequest.streamingLiveChapterId = streamingLiveChapterId;
			}
			return postUserPaidVirtualLiveScheduleRequest;
		}
	}
}
