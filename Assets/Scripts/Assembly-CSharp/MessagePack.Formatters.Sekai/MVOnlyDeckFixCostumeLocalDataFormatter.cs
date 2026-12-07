using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MVOnlyDeckFixCostumeLocalDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MVOnlyDeckFixCostumeLocalData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MVOnlyDeckFixCostumeLocalDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "characterId", 0 },
				{ "unit", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MVOnlyDeckFixCostumeLocalData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MVOnlyDeckFixCostumeLocalData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostumeLocalData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mVOnlyDeckFixCostumeLocalData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int characterId;
				string unit;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					characterId = 0;
					unit = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01c8;
								}
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
							else
							{
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01c8:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					characterId = 0;
					unit = null;
				}
				readSize = num7 - offset;
				mVOnlyDeckFixCostumeLocalData = new global::Sekai.MVOnlyDeckFixCostumeLocalData();
				mVOnlyDeckFixCostumeLocalData.characterId = characterId;
				mVOnlyDeckFixCostumeLocalData.unit = unit;
				mVOnlyDeckFixCostumeLocalData.OnAfterDeserialize();
			}
			return mVOnlyDeckFixCostumeLocalData;
		}
	}
}
