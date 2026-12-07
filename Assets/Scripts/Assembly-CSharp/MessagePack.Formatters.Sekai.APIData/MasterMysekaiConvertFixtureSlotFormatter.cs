using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiConvertFixtureSlotFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiConvertFixtureSlotFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "slotNoLowerLimit", 1 },
				{ "slotNoUpperLimit", 2 },
				{ "slotNoUpperLimitForMysekaiColorfulPass", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("slotNoLowerLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("slotNoUpperLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("slotNoUpperLimitForMysekaiColorfulPass")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.slotNoLowerLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.slotNoUpperLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.slotNoUpperLimitForMysekaiColorfulPass);
		}

		public global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot masterMysekaiConvertFixtureSlot;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiConvertFixtureSlot = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int slotNoLowerLimit;
				int slotNoUpperLimit;
				int slotNoUpperLimitForMysekaiColorfulPass;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					slotNoLowerLimit = 0;
					slotNoUpperLimit = 0;
					slotNoUpperLimitForMysekaiColorfulPass = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								slotNoUpperLimitForMysekaiColorfulPass = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								slotNoUpperLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								slotNoLowerLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					slotNoLowerLimit = 0;
					slotNoUpperLimit = 0;
					slotNoUpperLimitForMysekaiColorfulPass = 0;
				}
				readSize = num6 - offset;
				masterMysekaiConvertFixtureSlot = new global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot();
				masterMysekaiConvertFixtureSlot.id = id;
				masterMysekaiConvertFixtureSlot.slotNoLowerLimit = slotNoLowerLimit;
				masterMysekaiConvertFixtureSlot.slotNoUpperLimit = slotNoUpperLimit;
				masterMysekaiConvertFixtureSlot.slotNoUpperLimitForMysekaiColorfulPass = slotNoUpperLimitForMysekaiColorfulPass;
			}
			return masterMysekaiConvertFixtureSlot;
		}
	}
}
