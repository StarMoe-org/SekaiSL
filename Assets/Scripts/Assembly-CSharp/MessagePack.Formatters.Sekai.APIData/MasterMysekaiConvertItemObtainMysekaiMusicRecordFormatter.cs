using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiConvertItemObtainMysekaiMusicRecordFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiConvertItemObtainMysekaiMusicRecordFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiConvertItemObtainMysekaiMusicRecordType", 1 },
				{ "quantity", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiMusicRecordType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("quantity")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiConvertItemObtainMysekaiMusicRecordType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.quantity);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord masterMysekaiConvertItemObtainMysekaiMusicRecord;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiConvertItemObtainMysekaiMusicRecord = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string mysekaiConvertItemObtainMysekaiMusicRecordType;
				int quantity;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiConvertItemObtainMysekaiMusicRecordType = null;
					quantity = 0;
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
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0210;
									}
									id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
								else
								{
									mysekaiConvertItemObtainMysekaiMusicRecordType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								quantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
						}
						IL_0210:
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
					mysekaiConvertItemObtainMysekaiMusicRecordType = null;
					quantity = 0;
				}
				readSize = num7 - offset;
				masterMysekaiConvertItemObtainMysekaiMusicRecord = new global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord();
				masterMysekaiConvertItemObtainMysekaiMusicRecord.id = id;
				masterMysekaiConvertItemObtainMysekaiMusicRecord.mysekaiConvertItemObtainMysekaiMusicRecordType = mysekaiConvertItemObtainMysekaiMusicRecordType;
				masterMysekaiConvertItemObtainMysekaiMusicRecord.quantity = quantity;
				masterMysekaiConvertItemObtainMysekaiMusicRecord.OnAfterDeserialize();
			}
			return masterMysekaiConvertItemObtainMysekaiMusicRecord;
		}
	}
}
