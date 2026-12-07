using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterLimitedTimeMusicFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterLimitedTimeMusic>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterLimitedTimeMusicFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "musicId", 1 },
				{ "startAt", 2 },
				{ "endAt", 3 },
				{ "collaborationModeId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("collaborationModeId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterLimitedTimeMusic value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.collaborationModeId);
		}

		public global::Sekai.ApiData.MasterLimitedTimeMusic Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterLimitedTimeMusic masterLimitedTimeMusic;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterLimitedTimeMusic = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int musicId;
				long startAt;
				long endAt;
				int collaborationModeId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					musicId = 0;
					startAt = 0L;
					endAt = 0L;
					collaborationModeId = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								collaborationModeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 2:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 1:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					id = 0;
					musicId = 0;
					startAt = 0L;
					endAt = 0L;
					collaborationModeId = 0;
				}
				readSize = num6 - offset;
				masterLimitedTimeMusic = new global::Sekai.ApiData.MasterLimitedTimeMusic();
				masterLimitedTimeMusic.id = id;
				masterLimitedTimeMusic.musicId = musicId;
				masterLimitedTimeMusic.startAt = startAt;
				masterLimitedTimeMusic.endAt = endAt;
				masterLimitedTimeMusic.collaborationModeId = collaborationModeId;
			}
			return masterLimitedTimeMusic;
		}
	}
}
