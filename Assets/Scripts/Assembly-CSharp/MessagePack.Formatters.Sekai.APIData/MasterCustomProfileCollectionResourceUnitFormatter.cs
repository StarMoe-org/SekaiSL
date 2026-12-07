using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterCustomProfileCollectionResourceUnitFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCustomProfileCollectionResourceUnitFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "customProfileCollectionResourceId", 1 },
				{ "unit", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCollectionResourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customProfileCollectionResourceId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit masterCustomProfileCollectionResourceUnit;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCustomProfileCollectionResourceUnit = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int customProfileCollectionResourceId;
				string unit;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					customProfileCollectionResourceId = 0;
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
									customProfileCollectionResourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
							}
							else
							{
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					customProfileCollectionResourceId = 0;
					unit = null;
				}
				readSize = num7 - offset;
				masterCustomProfileCollectionResourceUnit = new global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit();
				masterCustomProfileCollectionResourceUnit.id = id;
				masterCustomProfileCollectionResourceUnit.customProfileCollectionResourceId = customProfileCollectionResourceId;
				masterCustomProfileCollectionResourceUnit.unit = unit;
				masterCustomProfileCollectionResourceUnit.OnAfterDeserialize();
			}
			return masterCustomProfileCollectionResourceUnit;
		}
	}
}
