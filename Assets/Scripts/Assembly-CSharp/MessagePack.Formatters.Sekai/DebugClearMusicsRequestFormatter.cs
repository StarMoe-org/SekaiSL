using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class DebugClearMusicsRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.DebugClearMusicsRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugClearMusicsRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "musicFrom", 0 },
				{ "musicTo", 1 },
				{ "musicDifficultyType", 2 },
				{ "isFullCombo", 3 },
				{ "isFullPerfect", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicFrom"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicTo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isFullCombo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isFullPerfect")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.DebugClearMusicsRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicFrom);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicTo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicDifficultyType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isFullCombo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isFullPerfect);
		}

		public global::Sekai.DebugClearMusicsRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.DebugClearMusicsRequest debugClearMusicsRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugClearMusicsRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int musicFrom;
				int musicTo;
				string musicDifficultyType;
				bool isFullCombo;
				bool isFullPerfect;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					musicFrom = 0;
					musicTo = 0;
					musicDifficultyType = null;
					isFullCombo = false;
					isFullPerfect = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								isFullPerfect = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
								isFullCombo = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								musicDifficultyType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								musicTo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								musicFrom = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					musicFrom = 0;
					musicTo = 0;
					musicDifficultyType = null;
					isFullCombo = false;
					isFullPerfect = false;
				}
				readSize = num7 - offset;
				debugClearMusicsRequest = new global::Sekai.DebugClearMusicsRequest();
				debugClearMusicsRequest.musicFrom = musicFrom;
				debugClearMusicsRequest.musicTo = musicTo;
				debugClearMusicsRequest.musicDifficultyType = musicDifficultyType;
				debugClearMusicsRequest.isFullCombo = isFullCombo;
				debugClearMusicsRequest.isFullPerfect = isFullPerfect;
			}
			return debugClearMusicsRequest;
		}
	}
}
