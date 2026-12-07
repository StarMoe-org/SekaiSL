using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserWorldBloomSupportDeckFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserWorldBloomSupportDeck>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserWorldBloomSupportDeckFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gameCharacterId", 0 },
				{ "eventId", 1 },
				{ "member1", 2 },
				{ "member2", 3 },
				{ "member3", 4 },
				{ "member4", 5 },
				{ "member5", 6 },
				{ "member6", 7 },
				{ "member7", 8 },
				{ "member8", 9 },
				{ "member9", 10 },
				{ "member10", 11 },
				{ "member11", 12 },
				{ "member12", 13 },
				{ "member13", 14 },
				{ "member14", 15 },
				{ "member15", 16 },
				{ "member16", 17 },
				{ "member17", 18 },
				{ "member18", 19 },
				{ "member19", 20 },
				{ "member20", 21 },
				{ "member21", 22 },
				{ "member22", 23 },
				{ "member23", 24 },
				{ "member24", 25 },
				{ "member25", 26 }
			};
			____stringByteKeys = new byte[27][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member6"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member7"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member8"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member9"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member10"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member11"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member12"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member13"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member14"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member15"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member16"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member17"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member18"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member19"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member20"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member21"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member22"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member23"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member24"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("member25")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserWorldBloomSupportDeck value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 27) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member3);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member4);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member5);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member6);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member7);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member8);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member9);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member10);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member11);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member12);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member13);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member14);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member15);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member16);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member17);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member18);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member19);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member20);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member21);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member22);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member23);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member24);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.member25);
		}

		public global::Sekai.ApiData.UserWorldBloomSupportDeck Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserWorldBloomSupportDeck userWorldBloomSupportDeck;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userWorldBloomSupportDeck = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gameCharacterId;
				int eventId;
				int member;
				int member2;
				int member3;
				int member4;
				int member5;
				int member6;
				int member7;
				int member8;
				int member9;
				int member10;
				int member11;
				int member12;
				int member13;
				int member14;
				int member15;
				int member16;
				int member17;
				int member18;
				int member19;
				int member20;
				int member21;
				int member22;
				int member23;
				int member24;
				int member25;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gameCharacterId = 0;
					eventId = 0;
					member = 0;
					member2 = 0;
					member3 = 0;
					member4 = 0;
					member5 = 0;
					member6 = 0;
					member7 = 0;
					member8 = 0;
					member9 = 0;
					member10 = 0;
					member11 = 0;
					member12 = 0;
					member13 = 0;
					member14 = 0;
					member15 = 0;
					member16 = 0;
					member17 = 0;
					member18 = 0;
					member19 = 0;
					member20 = 0;
					member21 = 0;
					member22 = 0;
					member23 = 0;
					member24 = 0;
					member25 = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 26u)
						{
							switch (value)
							{
							case 26:
								member25 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 25:
								member24 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 24:
								member23 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 23:
								member22 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 22:
								member21 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 21:
								member20 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 20:
								member19 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 19:
								member18 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 18:
								member17 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 17:
								member16 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 16:
								member15 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 15:
								member14 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 14:
								member13 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 13:
								member12 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 12:
								member11 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 11:
								member10 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 10:
								member9 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 9:
								member8 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 8:
								member7 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 7:
								member6 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 6:
								member5 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								member4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								member3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								member2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								member = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								gameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					gameCharacterId = 0;
					eventId = 0;
					member = 0;
					member2 = 0;
					member3 = 0;
					member4 = 0;
					member5 = 0;
					member6 = 0;
					member7 = 0;
					member8 = 0;
					member9 = 0;
					member10 = 0;
					member11 = 0;
					member12 = 0;
					member13 = 0;
					member14 = 0;
					member15 = 0;
					member16 = 0;
					member17 = 0;
					member18 = 0;
					member19 = 0;
					member20 = 0;
					member21 = 0;
					member22 = 0;
					member23 = 0;
					member24 = 0;
					member25 = 0;
				}
				readSize = num6 - offset;
				userWorldBloomSupportDeck = new global::Sekai.ApiData.UserWorldBloomSupportDeck();
				userWorldBloomSupportDeck.gameCharacterId = gameCharacterId;
				userWorldBloomSupportDeck.eventId = eventId;
				userWorldBloomSupportDeck.member1 = member;
				userWorldBloomSupportDeck.member2 = member2;
				userWorldBloomSupportDeck.member3 = member3;
				userWorldBloomSupportDeck.member4 = member4;
				userWorldBloomSupportDeck.member5 = member5;
				userWorldBloomSupportDeck.member6 = member6;
				userWorldBloomSupportDeck.member7 = member7;
				userWorldBloomSupportDeck.member8 = member8;
				userWorldBloomSupportDeck.member9 = member9;
				userWorldBloomSupportDeck.member10 = member10;
				userWorldBloomSupportDeck.member11 = member11;
				userWorldBloomSupportDeck.member12 = member12;
				userWorldBloomSupportDeck.member13 = member13;
				userWorldBloomSupportDeck.member14 = member14;
				userWorldBloomSupportDeck.member15 = member15;
				userWorldBloomSupportDeck.member16 = member16;
				userWorldBloomSupportDeck.member17 = member17;
				userWorldBloomSupportDeck.member18 = member18;
				userWorldBloomSupportDeck.member19 = member19;
				userWorldBloomSupportDeck.member20 = member20;
				userWorldBloomSupportDeck.member21 = member21;
				userWorldBloomSupportDeck.member22 = member22;
				userWorldBloomSupportDeck.member23 = member23;
				userWorldBloomSupportDeck.member24 = member24;
				userWorldBloomSupportDeck.member25 = member25;
			}
			return userWorldBloomSupportDeck;
		}
	}
}
