using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterStreamingLiveArchiveFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterStreamingLiveArchive>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterStreamingLiveArchiveFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualLiveId", 1 },
				{ "virtualLivePart", 2 },
				{ "streamingLiveSetlists", 3 },
				{ "playTime", 4 },
				{ "assetbundleName", 5 },
				{ "streamingLiveCategoryId", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePart"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveSetlists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveCategoryId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterStreamingLiveArchive value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLivePart);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveSetlist[]>().Serialize(ref bytes, num, value.streamingLiveSetlists, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.playTime, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.streamingLiveCategoryId);
		}

		public global::Sekai.MasterStreamingLiveArchive Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterStreamingLiveArchive masterStreamingLiveArchive;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterStreamingLiveArchive = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int virtualLiveId;
				int virtualLivePart;
				global::Sekai.MasterStreamingLiveSetlist[] streamingLiveSetlists;
				string playTime;
				string assetbundleName;
				int streamingLiveCategoryId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					virtualLiveId = 0;
					virtualLivePart = 0;
					streamingLiveSetlists = null;
					playTime = null;
					assetbundleName = null;
					streamingLiveCategoryId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								streamingLiveCategoryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								playTime = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								streamingLiveSetlists = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveSetlist[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					streamingLiveSetlists = null;
					playTime = null;
					assetbundleName = null;
					streamingLiveCategoryId = 0;
				}
				readSize = num7 - offset;
				masterStreamingLiveArchive = new global::Sekai.MasterStreamingLiveArchive();
				masterStreamingLiveArchive.id = id;
				masterStreamingLiveArchive.virtualLiveId = virtualLiveId;
				masterStreamingLiveArchive.virtualLivePart = virtualLivePart;
				masterStreamingLiveArchive.streamingLiveSetlists = streamingLiveSetlists;
				masterStreamingLiveArchive.playTime = playTime;
				masterStreamingLiveArchive.assetbundleName = assetbundleName;
				masterStreamingLiveArchive.streamingLiveCategoryId = streamingLiveCategoryId;
			}
			return masterStreamingLiveArchive;
		}
	}
}
