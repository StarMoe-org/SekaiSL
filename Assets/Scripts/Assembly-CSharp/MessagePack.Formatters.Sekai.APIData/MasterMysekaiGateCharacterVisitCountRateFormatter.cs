using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiGateCharacterVisitCountRateFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiGateCharacterVisitCountRateFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "characterCount1SpawnRate", 1 },
				{ "characterCount2SpawnRate", 2 },
				{ "characterCount3SpawnRate", 3 },
				{ "characterCount4SpawnRate", 4 },
				{ "characterCount5SpawnRate", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterCount1SpawnRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterCount2SpawnRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterCount3SpawnRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterCount4SpawnRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterCount5SpawnRate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.characterCount1SpawnRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.characterCount2SpawnRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.characterCount3SpawnRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.characterCount4SpawnRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.characterCount5SpawnRate);
		}

		public global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate masterMysekaiGateCharacterVisitCountRate;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiGateCharacterVisitCountRate = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				float characterCount1SpawnRate;
				float characterCount2SpawnRate;
				float characterCount3SpawnRate;
				float characterCount4SpawnRate;
				float characterCount5SpawnRate;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					characterCount1SpawnRate = 0f;
					characterCount2SpawnRate = 0f;
					characterCount3SpawnRate = 0f;
					characterCount4SpawnRate = 0f;
					characterCount5SpawnRate = 0f;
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
								characterCount5SpawnRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 4:
								characterCount4SpawnRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 3:
								characterCount3SpawnRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 2:
								characterCount2SpawnRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 1:
								characterCount1SpawnRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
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
					id = 0;
					characterCount1SpawnRate = 0f;
					characterCount2SpawnRate = 0f;
					characterCount3SpawnRate = 0f;
					characterCount4SpawnRate = 0f;
					characterCount5SpawnRate = 0f;
				}
				readSize = num6 - offset;
				masterMysekaiGateCharacterVisitCountRate = new global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate();
				masterMysekaiGateCharacterVisitCountRate.id = id;
				masterMysekaiGateCharacterVisitCountRate.characterCount1SpawnRate = characterCount1SpawnRate;
				masterMysekaiGateCharacterVisitCountRate.characterCount2SpawnRate = characterCount2SpawnRate;
				masterMysekaiGateCharacterVisitCountRate.characterCount3SpawnRate = characterCount3SpawnRate;
				masterMysekaiGateCharacterVisitCountRate.characterCount4SpawnRate = characterCount4SpawnRate;
				masterMysekaiGateCharacterVisitCountRate.characterCount5SpawnRate = characterCount5SpawnRate;
			}
			return masterMysekaiGateCharacterVisitCountRate;
		}
	}
}
