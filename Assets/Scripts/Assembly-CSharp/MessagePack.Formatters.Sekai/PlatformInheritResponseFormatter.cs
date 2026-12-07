using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class PlatformInheritResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PlatformInheritResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PlatformInheritResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "beforeUserGamedata", 0 },
				{ "afterUserGamedata", 1 },
				{ "credential", 2 },
				{ "userEventDeviceTransferRestrict", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeUserGamedata"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterUserGamedata"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("credential"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventDeviceTransferRestrict")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PlatformInheritResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGamedata>().Serialize(ref bytes, num, value.beforeUserGamedata, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGamedata>().Serialize(ref bytes, num, value.afterUserGamedata, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.credential, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserRestrictInfo>().Serialize(ref bytes, num, value.userEventDeviceTransferRestrict, formatterResolver);
		}

		public global::Sekai.PlatformInheritResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.PlatformInheritResponse platformInheritResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				platformInheritResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserGamedata beforeUserGamedata;
				global::Sekai.UserGamedata afterUserGamedata;
				string credential;
				global::Sekai.UserRestrictInfo userEventDeviceTransferRestrict;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					beforeUserGamedata = null;
					afterUserGamedata = null;
					credential = null;
					userEventDeviceTransferRestrict = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								userEventDeviceTransferRestrict = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRestrictInfo>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								credential = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								afterUserGamedata = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGamedata>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								beforeUserGamedata = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGamedata>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					beforeUserGamedata = null;
					afterUserGamedata = null;
					credential = null;
					userEventDeviceTransferRestrict = null;
				}
				readSize = num7 - offset;
				platformInheritResponse = new global::Sekai.PlatformInheritResponse();
				platformInheritResponse.beforeUserGamedata = beforeUserGamedata;
				platformInheritResponse.afterUserGamedata = afterUserGamedata;
				platformInheritResponse.credential = credential;
				platformInheritResponse.userEventDeviceTransferRestrict = userEventDeviceTransferRestrict;
			}
			return platformInheritResponse;
		}
	}
}
