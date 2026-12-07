using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterLiveMissionPathFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterLiveMissionPath>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterLiveMissionPathFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "liveMissionPeriodId", 1 },
				{ "costumeName", 2 },
				{ "character3dId1", 3 },
				{ "character3dId2", 4 },
				{ "maleAssetbundleName", 5 },
				{ "femaleAssetbundleName", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPeriodId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costumeName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3dId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maleAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("femaleAssetbundleName")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterLiveMissionPath value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.liveMissionPeriodId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.costumeName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character3dId1);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character3dId2);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.maleAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.femaleAssetbundleName, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterLiveMissionPath Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterLiveMissionPath masterLiveMissionPath;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterLiveMissionPath = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int liveMissionPeriodId;
				string costumeName;
				int character3dId;
				int character3dId2;
				string maleAssetbundleName;
				string femaleAssetbundleName;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					liveMissionPeriodId = 0;
					costumeName = null;
					character3dId = 0;
					character3dId2 = 0;
					maleAssetbundleName = null;
					femaleAssetbundleName = null;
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
								femaleAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								maleAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								character3dId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								character3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								costumeName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								liveMissionPeriodId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					liveMissionPeriodId = 0;
					costumeName = null;
					character3dId = 0;
					character3dId2 = 0;
					maleAssetbundleName = null;
					femaleAssetbundleName = null;
				}
				readSize = num7 - offset;
				masterLiveMissionPath = new global::Sekai.MasterLiveMissionPath();
				masterLiveMissionPath.id = id;
				masterLiveMissionPath.liveMissionPeriodId = liveMissionPeriodId;
				masterLiveMissionPath.costumeName = costumeName;
				masterLiveMissionPath.character3dId1 = character3dId;
				masterLiveMissionPath.character3dId2 = character3dId2;
				masterLiveMissionPath.maleAssetbundleName = maleAssetbundleName;
				masterLiveMissionPath.femaleAssetbundleName = femaleAssetbundleName;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterLiveMissionPath).OnAfterDeserialize();
			}
			return masterLiveMissionPath;
		}
	}
}
