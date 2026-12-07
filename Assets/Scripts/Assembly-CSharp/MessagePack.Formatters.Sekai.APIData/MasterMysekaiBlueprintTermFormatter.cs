using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiBlueprintTermFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiBlueprintTermFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiBlueprintId", 1 },
				{ "startAt", 2 },
				{ "endAt", 3 },
				{ "mysekaiBlueprintTermTabType", 4 },
				{ "mysekaiBlueprintTermMysekaiMaterialCostGroupId", 5 },
				{ "craftLimit", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTermTabType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTermMysekaiMaterialCostGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("craftLimit")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiBlueprintTerm value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiBlueprintId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiBlueprintTermTabType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiBlueprintTermMysekaiMaterialCostGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.craftLimit);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiBlueprintTerm Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprintTerm masterMysekaiBlueprintTerm;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiBlueprintTerm = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiBlueprintId;
				long startAt;
				long endAt;
				string mysekaiBlueprintTermTabType;
				int mysekaiBlueprintTermMysekaiMaterialCostGroupId;
				int craftLimit;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiBlueprintId = 0;
					startAt = 0L;
					endAt = 0L;
					mysekaiBlueprintTermTabType = null;
					mysekaiBlueprintTermMysekaiMaterialCostGroupId = 0;
					craftLimit = 0;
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
								craftLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								mysekaiBlueprintTermMysekaiMaterialCostGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								mysekaiBlueprintTermTabType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mysekaiBlueprintId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiBlueprintId = 0;
					startAt = 0L;
					endAt = 0L;
					mysekaiBlueprintTermTabType = null;
					mysekaiBlueprintTermMysekaiMaterialCostGroupId = 0;
					craftLimit = 0;
				}
				readSize = num7 - offset;
				masterMysekaiBlueprintTerm = new global::Sekai.ApiData.MasterMysekaiBlueprintTerm();
				masterMysekaiBlueprintTerm.id = id;
				masterMysekaiBlueprintTerm.mysekaiBlueprintId = mysekaiBlueprintId;
				masterMysekaiBlueprintTerm.startAt = startAt;
				masterMysekaiBlueprintTerm.endAt = endAt;
				masterMysekaiBlueprintTerm.mysekaiBlueprintTermTabType = mysekaiBlueprintTermTabType;
				masterMysekaiBlueprintTerm.mysekaiBlueprintTermMysekaiMaterialCostGroupId = mysekaiBlueprintTermMysekaiMaterialCostGroupId;
				masterMysekaiBlueprintTerm.craftLimit = craftLimit;
				masterMysekaiBlueprintTerm.OnAfterDeserialize();
			}
			return masterMysekaiBlueprintTerm;
		}
	}
}
