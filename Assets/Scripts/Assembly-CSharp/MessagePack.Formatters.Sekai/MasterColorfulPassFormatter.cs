using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterColorfulPassFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterColorfulPass>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterColorfulPassFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "resourceBoxId", 1 },
				{ "receivableDays", 2 },
				{ "presentSentence", 3 },
				{ "expireDays", 4 },
				{ "dailyPaidGachaSpinLimit", 5 },
				{ "challengeLivePointMultiple", 6 },
				{ "livePointMultiple", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("receivableDays"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("presentSentence"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("expireDays"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dailyPaidGachaSpinLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePointMultiple"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("livePointMultiple")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterColorfulPass value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.receivableDays);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.presentSentence, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.expireDays);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.dailyPaidGachaSpinLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.challengeLivePointMultiple);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.livePointMultiple);
		}

		public global::Sekai.MasterColorfulPass Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterColorfulPass masterColorfulPass;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterColorfulPass = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int resourceBoxId;
				int receivableDays;
				string presentSentence;
				int expireDays;
				int dailyPaidGachaSpinLimit;
				int challengeLivePointMultiple;
				int livePointMultiple;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					resourceBoxId = 0;
					receivableDays = 0;
					presentSentence = null;
					expireDays = 0;
					dailyPaidGachaSpinLimit = 0;
					challengeLivePointMultiple = 0;
					livePointMultiple = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								livePointMultiple = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								challengeLivePointMultiple = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								dailyPaidGachaSpinLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								expireDays = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								presentSentence = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								receivableDays = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					resourceBoxId = 0;
					receivableDays = 0;
					presentSentence = null;
					expireDays = 0;
					dailyPaidGachaSpinLimit = 0;
					challengeLivePointMultiple = 0;
					livePointMultiple = 0;
				}
				readSize = num7 - offset;
				masterColorfulPass = new global::Sekai.MasterColorfulPass();
				masterColorfulPass.id = id;
				masterColorfulPass.resourceBoxId = resourceBoxId;
				masterColorfulPass.receivableDays = receivableDays;
				masterColorfulPass.presentSentence = presentSentence;
				masterColorfulPass.expireDays = expireDays;
				masterColorfulPass.dailyPaidGachaSpinLimit = dailyPaidGachaSpinLimit;
				masterColorfulPass.challengeLivePointMultiple = challengeLivePointMultiple;
				masterColorfulPass.livePointMultiple = livePointMultiple;
			}
			return masterColorfulPass;
		}
	}
}
