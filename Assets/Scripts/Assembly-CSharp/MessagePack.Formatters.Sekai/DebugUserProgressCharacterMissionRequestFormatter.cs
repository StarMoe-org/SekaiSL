using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class DebugUserProgressCharacterMissionRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.DebugUserProgressCharacterMissionRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugUserProgressCharacterMissionRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userCharacterMissionV2Json", 0 },
				{ "seq", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterMissionV2Json"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.DebugUserProgressCharacterMissionRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterMissionV2>().Serialize(ref bytes, num, value.UserCharacterMissionV2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
		}

		public global::Sekai.DebugUserProgressCharacterMissionRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.DebugUserProgressCharacterMissionRequest debugUserProgressCharacterMissionRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugUserProgressCharacterMissionRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserCharacterMissionV2 userCharacterMissionV;
				int seq;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userCharacterMissionV = null;
					seq = 0;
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
							if (value != 0)
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
								if (value != 1)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01d8;
								}
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
							else
							{
								userCharacterMissionV = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterMissionV2>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01d8:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					userCharacterMissionV = null;
					seq = 0;
				}
				readSize = num7 - offset;
				debugUserProgressCharacterMissionRequest = new global::Sekai.DebugUserProgressCharacterMissionRequest();
				debugUserProgressCharacterMissionRequest.UserCharacterMissionV2 = userCharacterMissionV;
				debugUserProgressCharacterMissionRequest.seq = seq;
			}
			return debugUserProgressCharacterMissionRequest;
		}
	}
}
