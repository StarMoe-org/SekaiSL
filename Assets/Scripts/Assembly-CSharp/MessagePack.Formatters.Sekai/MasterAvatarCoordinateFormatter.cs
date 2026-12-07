using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterAvatarCoordinateFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterAvatarCoordinate>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterAvatarCoordinateFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "name", 2 },
				{ "skinColorCode", 3 },
				{ "assetbundleName", 4 },
				{ "costumeAssetbundleName", 5 },
				{ "accessoryPart", 6 },
				{ "accessoryAssetbundleName", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skinColorCode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costumeAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("accessoryPart"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("accessoryAssetbundleName")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterAvatarCoordinate value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.skinColorCode, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.costumeAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.accessoryPart, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.accessoryAssetbundleName, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterAvatarCoordinate Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterAvatarCoordinate = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int seq;
				string name;
				string skinColorCode;
				string assetbundleName;
				string costumeAssetbundleName;
				string accessoryPart;
				string accessoryAssetbundleName;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					seq = 0;
					name = null;
					skinColorCode = null;
					assetbundleName = null;
					costumeAssetbundleName = null;
					accessoryPart = null;
					accessoryAssetbundleName = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								accessoryAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								accessoryPart = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								costumeAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								skinColorCode = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					name = null;
					skinColorCode = null;
					assetbundleName = null;
					costumeAssetbundleName = null;
					accessoryPart = null;
					accessoryAssetbundleName = null;
				}
				readSize = num7 - offset;
				masterAvatarCoordinate = new global::Sekai.MasterAvatarCoordinate();
				masterAvatarCoordinate.id = id;
				masterAvatarCoordinate.seq = seq;
				masterAvatarCoordinate.name = name;
				masterAvatarCoordinate.skinColorCode = skinColorCode;
				masterAvatarCoordinate.assetbundleName = assetbundleName;
				masterAvatarCoordinate.costumeAssetbundleName = costumeAssetbundleName;
				masterAvatarCoordinate.accessoryPart = accessoryPart;
				masterAvatarCoordinate.accessoryAssetbundleName = accessoryAssetbundleName;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterAvatarCoordinate).OnAfterDeserialize();
			}
			return masterAvatarCoordinate;
		}
	}
}
