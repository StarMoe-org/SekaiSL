using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCharacterTalkActionPointFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCharacterTalkActionPointFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gameCharacterUnitId1ActionPoint", 1 },
				{ "gameCharacterUnitId2ActionPoint", 2 },
				{ "gameCharacterUnitId3ActionPoint", 3 },
				{ "gameCharacterUnitId4ActionPoint", 4 },
				{ "gameCharacterUnitId5ActionPoint", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId1ActionPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId2ActionPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId3ActionPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId4ActionPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId5ActionPoint")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId1ActionPoint);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId2ActionPoint);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId3ActionPoint);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId4ActionPoint);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId5ActionPoint);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCharacterTalkActionPoint = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gameCharacterUnitId2ActionPoint;
				int gameCharacterUnitId3ActionPoint;
				int id;
				int gameCharacterUnitId1ActionPoint;
				int gameCharacterUnitId4ActionPoint;
				int gameCharacterUnitId5ActionPoint;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gameCharacterUnitId2ActionPoint = 0;
					gameCharacterUnitId3ActionPoint = 0;
					id = 0;
					gameCharacterUnitId1ActionPoint = 0;
					gameCharacterUnitId4ActionPoint = 0;
					gameCharacterUnitId5ActionPoint = 0;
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
								gameCharacterUnitId5ActionPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								gameCharacterUnitId4ActionPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								gameCharacterUnitId3ActionPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								gameCharacterUnitId2ActionPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								gameCharacterUnitId1ActionPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					gameCharacterUnitId2ActionPoint = 0;
					gameCharacterUnitId3ActionPoint = 0;
					id = 0;
					gameCharacterUnitId1ActionPoint = 0;
					gameCharacterUnitId4ActionPoint = 0;
					gameCharacterUnitId5ActionPoint = 0;
				}
				readSize = num6 - offset;
				masterMysekaiCharacterTalkActionPoint = new global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint();
				masterMysekaiCharacterTalkActionPoint.gameCharacterUnitId2ActionPoint = gameCharacterUnitId2ActionPoint;
				masterMysekaiCharacterTalkActionPoint.gameCharacterUnitId3ActionPoint = gameCharacterUnitId3ActionPoint;
				masterMysekaiCharacterTalkActionPoint.id = id;
				masterMysekaiCharacterTalkActionPoint.gameCharacterUnitId1ActionPoint = gameCharacterUnitId1ActionPoint;
				masterMysekaiCharacterTalkActionPoint.gameCharacterUnitId4ActionPoint = gameCharacterUnitId4ActionPoint;
				masterMysekaiCharacterTalkActionPoint.gameCharacterUnitId5ActionPoint = gameCharacterUnitId5ActionPoint;
				masterMysekaiCharacterTalkActionPoint.OnAfterDeserialize();
			}
			return masterMysekaiCharacterTalkActionPoint;
		}
	}
}
