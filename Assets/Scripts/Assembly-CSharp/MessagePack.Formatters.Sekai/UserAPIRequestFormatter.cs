using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserAPIRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserAPIRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserAPIRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "platform", 0 },
				{ "deviceModel", 1 },
				{ "operatingSystem", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("platform"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deviceModel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("operatingSystem")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserAPIRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.platform, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.deviceModel, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.operatingSystem, formatterResolver);
		}

		public global::Sekai.UserAPIRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserAPIRequest userAPIRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userAPIRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string platform;
				string deviceModel;
				string operatingSystem;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					platform = null;
					deviceModel = null;
					operatingSystem = null;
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
									platform = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									deviceModel = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								operatingSystem = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					platform = null;
					deviceModel = null;
					operatingSystem = null;
				}
				readSize = num7 - offset;
				userAPIRequest = new global::Sekai.UserAPIRequest();
				userAPIRequest.platform = platform;
				userAPIRequest.deviceModel = deviceModel;
				userAPIRequest.operatingSystem = operatingSystem;
			}
			return userAPIRequest;
		}
	}
}
