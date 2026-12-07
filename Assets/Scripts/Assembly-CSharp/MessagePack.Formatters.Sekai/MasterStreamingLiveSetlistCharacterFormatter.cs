using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterStreamingLiveSetlistCharacterFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterStreamingLiveSetlistCharacter>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterStreamingLiveSetlistCharacterFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "streamingLiveSetListId", 1 },
				{ "virtualLivePart", 2 },
				{ "seq", 3 },
				{ "characterId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveSetListId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePart"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterStreamingLiveSetlistCharacter value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.streamingLiveSetListId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLivePart);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
		}

		public global::Sekai.MasterStreamingLiveSetlistCharacter Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterStreamingLiveSetlistCharacter masterStreamingLiveSetlistCharacter;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterStreamingLiveSetlistCharacter = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int streamingLiveSetListId;
				int virtualLivePart;
				int seq;
				int characterId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					streamingLiveSetListId = 0;
					virtualLivePart = 0;
					seq = 0;
					characterId = 0;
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
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								virtualLivePart = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								streamingLiveSetListId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					streamingLiveSetListId = 0;
					virtualLivePart = 0;
					seq = 0;
					characterId = 0;
				}
				readSize = num6 - offset;
				masterStreamingLiveSetlistCharacter = new global::Sekai.MasterStreamingLiveSetlistCharacter();
				masterStreamingLiveSetlistCharacter.id = id;
				masterStreamingLiveSetlistCharacter.streamingLiveSetListId = streamingLiveSetListId;
				masterStreamingLiveSetlistCharacter.virtualLivePart = virtualLivePart;
				masterStreamingLiveSetlistCharacter.seq = seq;
				masterStreamingLiveSetlistCharacter.characterId = characterId;
			}
			return masterStreamingLiveSetlistCharacter;
		}
	}
}
