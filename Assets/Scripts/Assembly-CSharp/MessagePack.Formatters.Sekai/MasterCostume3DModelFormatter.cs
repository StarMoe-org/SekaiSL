using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterCostume3DModelFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterCostume3DModel>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCostume3DModelFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "costume3dId", 1 },
				{ "unit", 2 },
				{ "assetbundleName", 3 },
				{ "headCostume3dAssetbundleType", 4 },
				{ "colorAssetbundleName", 5 },
				{ "thumbnailAssetbundleName", 6 },
				{ "part", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("headCostume3dAssetbundleType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnailAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("part")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterCostume3DModel value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costume3dId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.headCostume3dAssetbundleType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.colorAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnailAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.part, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterCostume3DModel Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterCostume3DModel masterCostume3DModel;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCostume3DModel = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int costume3dId;
				string unit;
				string assetbundleName;
				string headCostume3dAssetbundleType;
				string colorAssetbundleName;
				string thumbnailAssetbundleName;
				string part;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					costume3dId = 0;
					unit = null;
					assetbundleName = null;
					headCostume3dAssetbundleType = null;
					colorAssetbundleName = null;
					thumbnailAssetbundleName = null;
					part = null;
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
								part = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								thumbnailAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								colorAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								headCostume3dAssetbundleType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								costume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					costume3dId = 0;
					unit = null;
					assetbundleName = null;
					headCostume3dAssetbundleType = null;
					colorAssetbundleName = null;
					thumbnailAssetbundleName = null;
					part = null;
				}
				readSize = num7 - offset;
				masterCostume3DModel = new global::Sekai.MasterCostume3DModel();
				masterCostume3DModel.id = id;
				masterCostume3DModel.costume3dId = costume3dId;
				masterCostume3DModel.unit = unit;
				masterCostume3DModel.assetbundleName = assetbundleName;
				masterCostume3DModel.headCostume3dAssetbundleType = headCostume3dAssetbundleType;
				masterCostume3DModel.colorAssetbundleName = colorAssetbundleName;
				masterCostume3DModel.thumbnailAssetbundleName = thumbnailAssetbundleName;
				masterCostume3DModel.part = part;
				masterCostume3DModel.OnAfterDeserialize();
			}
			return masterCostume3DModel;
		}
	}
}
