using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterBoostFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterBoost>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterBoostFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "costBoost", 1 },
				{ "isEventOnly", 2 },
				{ "expRate", 3 },
				{ "rewardRate", 4 },
				{ "livePointRate", 5 },
				{ "eventPointRate", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costBoost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEventOnly"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("expRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewardRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("livePointRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventPointRate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterBoost value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costBoost);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEventOnly);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.expRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rewardRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.livePointRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventPointRate);
		}

		public global::Sekai.MasterBoost Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterBoost masterBoost;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterBoost = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isEventOnly;
				int expRate;
				int rewardRate;
				int id;
				int costBoost;
				int livePointRate;
				int eventPointRate;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					isEventOnly = false;
					expRate = 0;
					rewardRate = 0;
					id = 0;
					costBoost = 0;
					livePointRate = 0;
					eventPointRate = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								eventPointRate = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								livePointRate = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								rewardRate = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								expRate = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								isEventOnly = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 1:
								costBoost = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					isEventOnly = false;
					expRate = 0;
					rewardRate = 0;
					id = 0;
					costBoost = 0;
					livePointRate = 0;
					eventPointRate = 0;
				}
				readSize = num6 - offset;
				masterBoost = new global::Sekai.MasterBoost();
				masterBoost.isEventOnly = isEventOnly;
				masterBoost.expRate = expRate;
				masterBoost.rewardRate = rewardRate;
				masterBoost.id = id;
				masterBoost.costBoost = costBoost;
				masterBoost.livePointRate = livePointRate;
				masterBoost.eventPointRate = eventPointRate;
			}
			return masterBoost;
		}
	}
}
