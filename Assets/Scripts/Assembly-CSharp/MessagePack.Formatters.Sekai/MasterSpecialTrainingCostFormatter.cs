using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterSpecialTrainingCostFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterSpecialTrainingCost>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterSpecialTrainingCostFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "cardId", 0 },
				{ "seq", 1 },
				{ "cost", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cost")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterSpecialTrainingCost value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource>().Serialize(ref bytes, num, value.cost, formatterResolver);
		}

		public global::Sekai.MasterSpecialTrainingCost Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterSpecialTrainingCost masterSpecialTrainingCost;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterSpecialTrainingCost = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int cardId;
				int seq;
				global::Sekai.UserResource cost;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					cardId = 0;
					seq = 0;
					cost = null;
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
									cardId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
								else
								{
									seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
							}
							else
							{
								cost = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					cardId = 0;
					seq = 0;
					cost = null;
				}
				readSize = num7 - offset;
				masterSpecialTrainingCost = new global::Sekai.MasterSpecialTrainingCost();
				masterSpecialTrainingCost.cardId = cardId;
				masterSpecialTrainingCost.seq = seq;
				masterSpecialTrainingCost.cost = cost;
			}
			return masterSpecialTrainingCost;
		}
	}
}
