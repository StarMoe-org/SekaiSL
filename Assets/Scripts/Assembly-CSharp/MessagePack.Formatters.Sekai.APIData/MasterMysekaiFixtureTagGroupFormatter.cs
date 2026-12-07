using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiFixtureTagGroupFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiFixtureTagGroupFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiFixtureTagId1", 1 },
				{ "mysekaiFixtureTagId2", 2 },
				{ "mysekaiFixtureTagId3", 3 },
				{ "mysekaiFixtureTagId4", 4 },
				{ "mysekaiFixtureTagId5", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagId4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagId5")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureTagId1);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureTagId2);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureTagId3);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureTagId4);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureTagId5);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiFixtureTagGroup Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiFixtureTagGroup masterMysekaiFixtureTagGroup;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiFixtureTagGroup = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiFixtureTagId;
				int mysekaiFixtureTagId2;
				int id;
				int mysekaiFixtureTagId3;
				int mysekaiFixtureTagId4;
				int mysekaiFixtureTagId5;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiFixtureTagId = 0;
					mysekaiFixtureTagId2 = 0;
					id = 0;
					mysekaiFixtureTagId3 = 0;
					mysekaiFixtureTagId4 = 0;
					mysekaiFixtureTagId5 = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								mysekaiFixtureTagId5 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								mysekaiFixtureTagId4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								mysekaiFixtureTagId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								mysekaiFixtureTagId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								mysekaiFixtureTagId3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					mysekaiFixtureTagId = 0;
					mysekaiFixtureTagId2 = 0;
					id = 0;
					mysekaiFixtureTagId3 = 0;
					mysekaiFixtureTagId4 = 0;
					mysekaiFixtureTagId5 = 0;
				}
				readSize = num6 - offset;
				masterMysekaiFixtureTagGroup = new global::Sekai.ApiData.MasterMysekaiFixtureTagGroup();
				masterMysekaiFixtureTagGroup.mysekaiFixtureTagId2 = mysekaiFixtureTagId;
				masterMysekaiFixtureTagGroup.mysekaiFixtureTagId3 = mysekaiFixtureTagId2;
				masterMysekaiFixtureTagGroup.id = id;
				masterMysekaiFixtureTagGroup.mysekaiFixtureTagId1 = mysekaiFixtureTagId3;
				masterMysekaiFixtureTagGroup.mysekaiFixtureTagId4 = mysekaiFixtureTagId4;
				masterMysekaiFixtureTagGroup.mysekaiFixtureTagId5 = mysekaiFixtureTagId5;
				masterMysekaiFixtureTagGroup.OnAfterDeserialize();
			}
			return masterMysekaiFixtureTagGroup;
		}
	}
}
