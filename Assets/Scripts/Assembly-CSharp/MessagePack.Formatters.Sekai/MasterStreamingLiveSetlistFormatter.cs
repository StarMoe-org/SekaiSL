using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterStreamingLiveSetlistFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterStreamingLiveSetlist>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterStreamingLiveSetlistFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualLiveId", 1 },
				{ "virtualLivePart", 2 },
				{ "seq", 3 },
				{ "chapterId", 4 },
				{ "name", 5 },
				{ "characterIds", 6 },
				{ "virtualLiveSetlistType", 7 },
				{ "musicId", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePart"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("chapterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveSetlistType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterStreamingLiveSetlist value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLivePart);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.chapterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.characterIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveSetlistType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
		}

		public global::Sekai.MasterStreamingLiveSetlist Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterStreamingLiveSetlist masterStreamingLiveSetlist;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterStreamingLiveSetlist = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int virtualLiveId;
				int virtualLivePart;
				int seq;
				int chapterId;
				string name;
				int[] characterIds;
				string virtualLiveSetlistType;
				int musicId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					virtualLiveId = 0;
					virtualLivePart = 0;
					seq = 0;
					chapterId = 0;
					name = null;
					characterIds = null;
					virtualLiveSetlistType = null;
					musicId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								virtualLiveSetlistType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								characterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								chapterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								virtualLivePart = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								virtualLiveId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					virtualLiveId = 0;
					virtualLivePart = 0;
					seq = 0;
					chapterId = 0;
					name = null;
					characterIds = null;
					virtualLiveSetlistType = null;
					musicId = 0;
				}
				readSize = num7 - offset;
				masterStreamingLiveSetlist = new global::Sekai.MasterStreamingLiveSetlist();
				masterStreamingLiveSetlist.id = id;
				masterStreamingLiveSetlist.virtualLiveId = virtualLiveId;
				masterStreamingLiveSetlist.virtualLivePart = virtualLivePart;
				masterStreamingLiveSetlist.seq = seq;
				masterStreamingLiveSetlist.chapterId = chapterId;
				masterStreamingLiveSetlist.name = name;
				masterStreamingLiveSetlist.characterIds = characterIds;
				masterStreamingLiveSetlist.virtualLiveSetlistType = virtualLiveSetlistType;
				masterStreamingLiveSetlist.musicId = musicId;
			}
			return masterStreamingLiveSetlist;
		}
	}
}
