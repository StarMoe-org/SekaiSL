using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MVOnlyDeckCostumeLocalDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MVOnlyDeckCostumeLocalData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MVOnlyDeckCostumeLocalDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "memberIndex", 0 },
				{ "headCostume3dId", 1 },
				{ "hairCostume3dId", 2 },
				{ "bodyCostume3dId", 3 },
				{ "unit", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("memberIndex"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("headCostume3dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hairCostume3dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bodyCostume3dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MVOnlyDeckCostumeLocalData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.memberIndex);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.headCostume3dId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.hairCostume3dId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bodyCostume3dId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MVOnlyDeckCostumeLocalData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mVOnlyDeckCostumeLocalData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int memberIndex;
				int headCostume3dId;
				int hairCostume3dId;
				int bodyCostume3dId;
				string unit;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					memberIndex = 0;
					headCostume3dId = 0;
					hairCostume3dId = 0;
					bodyCostume3dId = 0;
					unit = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								bodyCostume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								hairCostume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								headCostume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								memberIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					memberIndex = 0;
					headCostume3dId = 0;
					hairCostume3dId = 0;
					bodyCostume3dId = 0;
					unit = null;
				}
				readSize = num7 - offset;
				mVOnlyDeckCostumeLocalData = new global::Sekai.MVOnlyDeckCostumeLocalData();
				mVOnlyDeckCostumeLocalData.memberIndex = memberIndex;
				mVOnlyDeckCostumeLocalData.headCostume3dId = headCostume3dId;
				mVOnlyDeckCostumeLocalData.hairCostume3dId = hairCostume3dId;
				mVOnlyDeckCostumeLocalData.bodyCostume3dId = bodyCostume3dId;
				mVOnlyDeckCostumeLocalData.unit = unit;
				mVOnlyDeckCostumeLocalData.OnAfterDeserialize();
			}
			return mVOnlyDeckCostumeLocalData;
		}
	}
}
