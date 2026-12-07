using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserPlayerFrameChangeAttachedResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserPlayerFrameChangeAttachedResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "updatedResources", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num2 + (num + offset), value.updatedResources, formatterResolver);
		}

		public global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse userPlayerFrameChangeAttachedResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userPlayerFrameChangeAttachedResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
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
							updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					updatedResources = null;
				}
				readSize = num7 - offset;
				userPlayerFrameChangeAttachedResponse = new global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse();
				userPlayerFrameChangeAttachedResponse.updatedResources = updatedResources;
			}
			return userPlayerFrameChangeAttachedResponse;
		}
	}
}
