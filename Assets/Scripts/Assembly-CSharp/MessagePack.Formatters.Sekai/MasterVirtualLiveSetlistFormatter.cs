using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterVirtualLiveSetlistFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterVirtualLiveSetlist>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterVirtualLiveSetlistFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualLiveId", 1 },
				{ "seq", 2 },
				{ "virtualLiveSetlistType", 3 },
				{ "assetbundleName", 4 },
				{ "virtualLiveStageId", 5 },
				{ "musicVocalId", 6 },
				{ "musicId", 7 },
				{ "musicVideoDataId", 8 },
				{ "character3dId1", 9 },
				{ "character3dId2", 10 },
				{ "character3dId3", 11 },
				{ "character3dId4", 12 },
				{ "character3dId5", 13 },
				{ "character3dId6", 14 }
			};
			____stringByteKeys = new byte[15][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveSetlistType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveStageId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVideoDataId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId6")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterVirtualLiveSetlist value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 15) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveSetlistType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.virtualLiveStageId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.musicVocalId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.musicId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.musicVideoDataId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.character3dId1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.character3dId2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.character3dId3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.character3dId4, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.character3dId5, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.character3dId6, formatterResolver);
		}

		public global::Sekai.MasterVirtualLiveSetlist Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterVirtualLiveSetlist masterVirtualLiveSetlist;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterVirtualLiveSetlist = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? character3dId;
				int? character3dId2;
				int? character3dId3;
				int? character3dId4;
				int? character3dId5;
				int? character3dId6;
				int? musicVideoDataId;
				int? musicId;
				int? musicVocalId;
				int? virtualLiveStageId;
				string assetbundleName;
				string virtualLiveSetlistType;
				int seq;
				int virtualLiveId;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					character3dId = null;
					character3dId2 = null;
					character3dId3 = null;
					character3dId4 = null;
					character3dId5 = null;
					character3dId6 = null;
					musicVideoDataId = null;
					musicId = null;
					musicVocalId = null;
					virtualLiveStageId = null;
					assetbundleName = null;
					virtualLiveSetlistType = null;
					seq = 0;
					virtualLiveId = 0;
					id = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 14u)
						{
							switch (value)
							{
							case 14:
								character3dId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								character3dId2 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								character3dId3 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								character3dId4 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								character3dId5 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 9:
								character3dId6 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								musicVideoDataId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								musicId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								musicVocalId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								virtualLiveStageId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								virtualLiveSetlistType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								virtualLiveId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					character3dId = null;
					character3dId2 = null;
					character3dId3 = null;
					character3dId4 = null;
					character3dId5 = null;
					character3dId6 = null;
					musicVideoDataId = null;
					musicId = null;
					musicVocalId = null;
					virtualLiveStageId = null;
					assetbundleName = null;
					virtualLiveSetlistType = null;
					seq = 0;
					virtualLiveId = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterVirtualLiveSetlist = new global::Sekai.MasterVirtualLiveSetlist();
				masterVirtualLiveSetlist.id = id;
				masterVirtualLiveSetlist.virtualLiveId = virtualLiveId;
				masterVirtualLiveSetlist.seq = seq;
				masterVirtualLiveSetlist.virtualLiveSetlistType = virtualLiveSetlistType;
				masterVirtualLiveSetlist.assetbundleName = assetbundleName;
				masterVirtualLiveSetlist.virtualLiveStageId = virtualLiveStageId;
				masterVirtualLiveSetlist.musicVocalId = musicVocalId;
				masterVirtualLiveSetlist.musicId = musicId;
				masterVirtualLiveSetlist.musicVideoDataId = musicVideoDataId;
				masterVirtualLiveSetlist.character3dId1 = character3dId6;
				masterVirtualLiveSetlist.character3dId2 = character3dId5;
				masterVirtualLiveSetlist.character3dId3 = character3dId4;
				masterVirtualLiveSetlist.character3dId4 = character3dId3;
				masterVirtualLiveSetlist.character3dId5 = character3dId2;
				masterVirtualLiveSetlist.character3dId6 = character3dId;
			}
			return masterVirtualLiveSetlist;
		}
	}
}
