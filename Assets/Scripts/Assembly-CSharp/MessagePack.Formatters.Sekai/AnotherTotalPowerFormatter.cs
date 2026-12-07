using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class AnotherTotalPowerFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.AnotherTotalPower>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public AnotherTotalPowerFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "totalPower", 0 },
				{ "originalTotalPower", 1 },
				{ "basicCardTotalPower", 2 },
				{ "areaItemBonus", 3 },
				{ "characterRankBonus", 4 },
				{ "honorBonus", 5 },
				{ "mysekaiFixtureGameCharacterPerformanceBonus", 6 },
				{ "mysekaiGateLevelBonus", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalPower"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("originalTotalPower"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("basicCardTotalPower"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItemBonus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRankBonus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorBonus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureGameCharacterPerformanceBonus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateLevelBonus")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.AnotherTotalPower value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalPower);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.originalTotalPower);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.basicCardTotalPower);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.areaItemBonus);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterRankBonus);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.honorBonus);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureGameCharacterPerformanceBonus);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGateLevelBonus);
		}

		public global::Sekai.AnotherTotalPower Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.AnotherTotalPower anotherTotalPower;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				anotherTotalPower = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int totalPower;
				int originalTotalPower;
				int basicCardTotalPower;
				int areaItemBonus;
				int characterRankBonus;
				int honorBonus;
				int mysekaiFixtureGameCharacterPerformanceBonus;
				int mysekaiGateLevelBonus;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					totalPower = 0;
					originalTotalPower = 0;
					basicCardTotalPower = 0;
					areaItemBonus = 0;
					characterRankBonus = 0;
					honorBonus = 0;
					mysekaiFixtureGameCharacterPerformanceBonus = 0;
					mysekaiGateLevelBonus = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								mysekaiGateLevelBonus = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 6:
								mysekaiFixtureGameCharacterPerformanceBonus = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								honorBonus = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								characterRankBonus = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								areaItemBonus = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								basicCardTotalPower = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								originalTotalPower = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								totalPower = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					totalPower = 0;
					originalTotalPower = 0;
					basicCardTotalPower = 0;
					areaItemBonus = 0;
					characterRankBonus = 0;
					honorBonus = 0;
					mysekaiFixtureGameCharacterPerformanceBonus = 0;
					mysekaiGateLevelBonus = 0;
				}
				readSize = num6 - offset;
				anotherTotalPower = new global::Sekai.AnotherTotalPower();
				anotherTotalPower.totalPower = totalPower;
				anotherTotalPower.originalTotalPower = originalTotalPower;
				anotherTotalPower.basicCardTotalPower = basicCardTotalPower;
				anotherTotalPower.areaItemBonus = areaItemBonus;
				anotherTotalPower.characterRankBonus = characterRankBonus;
				anotherTotalPower.honorBonus = honorBonus;
				anotherTotalPower.mysekaiFixtureGameCharacterPerformanceBonus = mysekaiFixtureGameCharacterPerformanceBonus;
				anotherTotalPower.mysekaiGateLevelBonus = mysekaiGateLevelBonus;
			}
			return anotherTotalPower;
		}
	}
}
