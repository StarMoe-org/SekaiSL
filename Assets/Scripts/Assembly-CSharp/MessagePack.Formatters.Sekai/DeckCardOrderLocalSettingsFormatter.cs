using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class DeckCardOrderLocalSettingsFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.DeckCardOrderLocalSettings>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DeckCardOrderLocalSettingsFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "DeckCardOrders", 0 },
				{ "LastEditedDeckId", 1 },
				{ "EnhancedDeckCardOrders", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("DeckCardOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LastEditedDeckId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("EnhancedDeckCardOrders")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.DeckCardOrderLocalSettings value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>>().Serialize(ref bytes, num, value.DeckCardOrders, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.LastEditedDeckId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>>().Serialize(ref bytes, num, value.EnhancedDeckCardOrders, formatterResolver);
		}

		public global::Sekai.DeckCardOrderLocalSettings Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.DeckCardOrderLocalSettings deckCardOrderLocalSettings;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				deckCardOrderLocalSettings = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> deckCardOrders;
				int lastEditedDeckId;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>> enhancedDeckCardOrders;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					deckCardOrders = null;
					lastEditedDeckId = 0;
					enhancedDeckCardOrders = null;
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
										goto IL_0221;
									}
									deckCardOrders = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									lastEditedDeckId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
							}
							else
							{
								enhancedDeckCardOrders = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0221:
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
					deckCardOrders = null;
					lastEditedDeckId = 0;
					enhancedDeckCardOrders = null;
				}
				readSize = num7 - offset;
				deckCardOrderLocalSettings = new global::Sekai.DeckCardOrderLocalSettings();
				deckCardOrderLocalSettings.DeckCardOrders = deckCardOrders;
				deckCardOrderLocalSettings.LastEditedDeckId = lastEditedDeckId;
				deckCardOrderLocalSettings.EnhancedDeckCardOrders = enhancedDeckCardOrders;
			}
			return deckCardOrderLocalSettings;
		}
	}
}
