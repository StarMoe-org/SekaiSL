using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserGachaSpinObtainPrizeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserGachaSpinObtainPrize>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserGachaSpinObtainPrizeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "card", 0 },
				{ "newFlg", 1 },
				{ "gachaLotteryType", 2 },
				{ "costume3d", 3 },
				{ "cardExtra", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("card"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("newFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaLotteryType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3d"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExtra")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserGachaSpinObtainPrize value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource>().Serialize(ref bytes, num, value.card, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.newFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gachaLotteryType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.costume3d, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.cardExtra, formatterResolver);
		}

		public global::Sekai.UserGachaSpinObtainPrize Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserGachaSpinObtainPrize userGachaSpinObtainPrize;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userGachaSpinObtainPrize = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserResource card;
				bool newFlg;
				string gachaLotteryType;
				global::Sekai.UserResource[] costume3d;
				global::Sekai.UserResource[] cardExtra;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					card = null;
					newFlg = false;
					gachaLotteryType = null;
					costume3d = null;
					cardExtra = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								cardExtra = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								costume3d = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								gachaLotteryType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								newFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							default:
								card = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					card = null;
					newFlg = false;
					gachaLotteryType = null;
					costume3d = null;
					cardExtra = null;
				}
				readSize = num7 - offset;
				userGachaSpinObtainPrize = new global::Sekai.UserGachaSpinObtainPrize();
				userGachaSpinObtainPrize.card = card;
				userGachaSpinObtainPrize.newFlg = newFlg;
				userGachaSpinObtainPrize.gachaLotteryType = gachaLotteryType;
				userGachaSpinObtainPrize.costume3d = costume3d;
				userGachaSpinObtainPrize.cardExtra = cardExtra;
			}
			return userGachaSpinObtainPrize;
		}
	}
}
