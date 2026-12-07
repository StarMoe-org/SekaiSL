using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterEpisodeMusicVideoCostumeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterEpisodeMusicVideoCostume>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterEpisodeMusicVideoCostumeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "musicVocalId", 1 },
				{ "character3dId1", 2 },
				{ "character3dId2", 3 },
				{ "character3dId3", 4 },
				{ "character3dId4", 5 },
				{ "character3dId5", 6 },
				{ "character3dId6", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId6")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterEpisodeMusicVideoCostume value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicVocalId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character3dId1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character3dId2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character3dId3);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character3dId4);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character3dId5);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character3dId6);
		}

		public global::Sekai.MasterEpisodeMusicVideoCostume Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterEpisodeMusicVideoCostume masterEpisodeMusicVideoCostume;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterEpisodeMusicVideoCostume = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int musicVocalId;
				int character3dId;
				int character3dId2;
				int character3dId3;
				int character3dId4;
				int character3dId5;
				int character3dId6;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					musicVocalId = 0;
					character3dId = 0;
					character3dId2 = 0;
					character3dId3 = 0;
					character3dId4 = 0;
					character3dId5 = 0;
					character3dId6 = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								character3dId6 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 6:
								character3dId5 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								character3dId4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								character3dId3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								character3dId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								character3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								musicVocalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					musicVocalId = 0;
					character3dId = 0;
					character3dId2 = 0;
					character3dId3 = 0;
					character3dId4 = 0;
					character3dId5 = 0;
					character3dId6 = 0;
				}
				readSize = num6 - offset;
				masterEpisodeMusicVideoCostume = new global::Sekai.MasterEpisodeMusicVideoCostume();
				masterEpisodeMusicVideoCostume.id = id;
				masterEpisodeMusicVideoCostume.musicVocalId = musicVocalId;
				masterEpisodeMusicVideoCostume.character3dId1 = character3dId;
				masterEpisodeMusicVideoCostume.character3dId2 = character3dId2;
				masterEpisodeMusicVideoCostume.character3dId3 = character3dId3;
				masterEpisodeMusicVideoCostume.character3dId4 = character3dId4;
				masterEpisodeMusicVideoCostume.character3dId5 = character3dId5;
				masterEpisodeMusicVideoCostume.character3dId6 = character3dId6;
			}
			return masterEpisodeMusicVideoCostume;
		}
	}
}
