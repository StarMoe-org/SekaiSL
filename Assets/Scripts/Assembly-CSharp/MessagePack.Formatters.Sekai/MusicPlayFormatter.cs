using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicPlayFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicPlay>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MusicPlayFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "playStartAt", 0 },
				{ "musicTrackType", 1 },
				{ "musicId", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicTrackType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicPlay value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.playStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicTrackType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
		}

		public global::Sekai.MusicPlay Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicPlay musicPlay;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				musicPlay = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long playStartAt;
				string musicTrackType;
				int musicId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					playStartAt = 0L;
					musicTrackType = null;
					musicId = 0;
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
										goto IL_0214;
									}
									playStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								}
								else
								{
									musicTrackType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
						}
						IL_0214:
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
					playStartAt = 0L;
					musicTrackType = null;
					musicId = 0;
				}
				readSize = num7 - offset;
				musicPlay = new global::Sekai.MusicPlay();
				musicPlay.playStartAt = playStartAt;
				musicPlay.musicTrackType = musicTrackType;
				musicPlay.musicId = musicId;
			}
			return musicPlay;
		}
	}
}
