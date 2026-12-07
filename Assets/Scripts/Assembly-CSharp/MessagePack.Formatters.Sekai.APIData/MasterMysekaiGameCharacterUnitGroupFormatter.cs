using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiGameCharacterUnitGroupFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiGameCharacterUnitGroupFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gameCharacterUnitId1", 1 },
				{ "gameCharacterUnitId2", 2 },
				{ "gameCharacterUnitId3", 3 },
				{ "gameCharacterUnitId4", 4 },
				{ "gameCharacterUnitId5", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId5")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId1);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId2);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId3);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId4);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId5);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup masterMysekaiGameCharacterUnitGroup;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiGameCharacterUnitGroup = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gameCharacterUnitId;
				int gameCharacterUnitId2;
				int id;
				int gameCharacterUnitId3;
				int gameCharacterUnitId4;
				int gameCharacterUnitId5;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gameCharacterUnitId = 0;
					gameCharacterUnitId2 = 0;
					id = 0;
					gameCharacterUnitId3 = 0;
					gameCharacterUnitId4 = 0;
					gameCharacterUnitId5 = 0;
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
								gameCharacterUnitId5 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								gameCharacterUnitId4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								gameCharacterUnitId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								gameCharacterUnitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								gameCharacterUnitId3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					gameCharacterUnitId = 0;
					gameCharacterUnitId2 = 0;
					id = 0;
					gameCharacterUnitId3 = 0;
					gameCharacterUnitId4 = 0;
					gameCharacterUnitId5 = 0;
				}
				readSize = num6 - offset;
				masterMysekaiGameCharacterUnitGroup = new global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup();
				masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId2 = gameCharacterUnitId;
				masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId3 = gameCharacterUnitId2;
				masterMysekaiGameCharacterUnitGroup.id = id;
				masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId1 = gameCharacterUnitId3;
				masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId4 = gameCharacterUnitId4;
				masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId5 = gameCharacterUnitId5;
				masterMysekaiGameCharacterUnitGroup.OnAfterDeserialize();
			}
			return masterMysekaiGameCharacterUnitGroup;
		}
	}
}
