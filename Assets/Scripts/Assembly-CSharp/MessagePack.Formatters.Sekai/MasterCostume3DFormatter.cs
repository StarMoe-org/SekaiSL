using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterCostume3DFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterCostume3D>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCostume3DFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "costume3dGroupId", 2 },
				{ "costume3dType", 3 },
				{ "name", 4 },
				{ "partType", 5 },
				{ "colorId", 6 },
				{ "colorName", 7 },
				{ "characterId", 8 },
				{ "costume3dRarity", 9 },
				{ "howToObtain", 10 },
				{ "assetbundleName", 11 },
				{ "designer", 12 },
				{ "publishedAt", 13 },
				{ "archivePublishedAt", 14 },
				{ "archiveDisplayType", 15 }
			};
			____stringByteKeys = new byte[16][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("partType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dRarity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("howToObtain"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("designer"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("publishedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archivePublishedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archiveDisplayType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterCostume3D value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 16) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costume3dGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.costume3dType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.partType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.colorId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.colorName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.costume3dRarity, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.howToObtain, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.designer, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.publishedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.archivePublishedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.archiveDisplayType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterCostume3D Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterCostume3D masterCostume3D;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCostume3D = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int seq;
				int costume3dGroupId;
				string costume3dType;
				string name;
				string partType;
				int colorId;
				string colorName;
				int characterId;
				string costume3dRarity;
				string howToObtain;
				string assetbundleName;
				string designer;
				long publishedAt;
				long archivePublishedAt;
				string archiveDisplayType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					seq = 0;
					costume3dGroupId = 0;
					costume3dType = null;
					name = null;
					partType = null;
					colorId = 0;
					colorName = null;
					characterId = 0;
					costume3dRarity = null;
					howToObtain = null;
					assetbundleName = null;
					designer = null;
					publishedAt = 0L;
					archivePublishedAt = 0L;
					archiveDisplayType = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 15u)
						{
							switch (value)
							{
							case 15:
								archiveDisplayType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 14:
								archivePublishedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 13:
								publishedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 12:
								designer = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								howToObtain = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								costume3dRarity = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								colorName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								colorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								partType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								costume3dType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								costume3dGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					seq = 0;
					costume3dGroupId = 0;
					costume3dType = null;
					name = null;
					partType = null;
					colorId = 0;
					colorName = null;
					characterId = 0;
					costume3dRarity = null;
					howToObtain = null;
					assetbundleName = null;
					designer = null;
					publishedAt = 0L;
					archivePublishedAt = 0L;
					archiveDisplayType = null;
				}
				readSize = num7 - offset;
				masterCostume3D = new global::Sekai.MasterCostume3D();
				masterCostume3D.id = id;
				masterCostume3D.seq = seq;
				masterCostume3D.costume3dGroupId = costume3dGroupId;
				masterCostume3D.costume3dType = costume3dType;
				masterCostume3D.name = name;
				masterCostume3D.partType = partType;
				masterCostume3D.colorId = colorId;
				masterCostume3D.colorName = colorName;
				masterCostume3D.characterId = characterId;
				masterCostume3D.costume3dRarity = costume3dRarity;
				masterCostume3D.howToObtain = howToObtain;
				masterCostume3D.assetbundleName = assetbundleName;
				masterCostume3D.designer = designer;
				masterCostume3D.publishedAt = publishedAt;
				masterCostume3D.archivePublishedAt = archivePublishedAt;
				masterCostume3D.archiveDisplayType = archiveDisplayType;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterCostume3D).OnAfterDeserialize();
			}
			return masterCostume3D;
		}
	}
}
