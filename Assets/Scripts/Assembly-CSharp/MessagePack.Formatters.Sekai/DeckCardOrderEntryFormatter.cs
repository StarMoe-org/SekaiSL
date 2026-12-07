using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class DeckCardOrderEntryFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.DeckCardOrderEntry>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DeckCardOrderEntryFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "CardId", 0 },
				{ "SetOrder", 1 },
				{ "DeckIndex", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CardId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SetOrder"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("DeckIndex")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.DeckCardOrderEntry value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.CardId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.SetOrder);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.DeckIndex);
		}

		public global::Sekai.DeckCardOrderEntry Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.DeckCardOrderEntry result;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					result = default;
					int cardId = 0;
					int deckIndex = 0;
					int setOrder = 0;
					int num4 = num3;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num4, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num4);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num4);
										goto IL_02af;
									}
									cardId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num4, out readSize);
									result = new global::Sekai.DeckCardOrderEntry
									{
										CardId = cardId,
										SetOrder = setOrder,
										DeckIndex = deckIndex
									};
								}
								else
								{
									setOrder = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num4, out readSize);
									result = new global::Sekai.DeckCardOrderEntry
									{
										CardId = cardId,
										SetOrder = setOrder,
										DeckIndex = deckIndex
									};
								}
							}
							else
							{
								deckIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num4, out readSize);
								result = new global::Sekai.DeckCardOrderEntry
								{
									CardId = cardId,
									SetOrder = setOrder,
									DeckIndex = deckIndex
								};
							}
						}
						IL_02af:
						num6 = readSize;
						if (num == 1)
						{
							break;
						}
						num4 = num6 + (num5 + num4);
						num += -1;
					}
					num7 = num6 + (num5 + num4);
				}
				else
				{
					int num8 = num2 + offset;
					result = default;
					num7 = num8;
				}
				readSize = num7 - offset;
				return result;
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
