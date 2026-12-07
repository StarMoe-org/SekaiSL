using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserGachaResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserGachaResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserGachaResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "consumedCosts", 0 },
				{ "obtainPrizes", 1 },
				{ "obtainGachaCeilItems", 2 },
				{ "obtainGachaBonusItems", 3 },
				{ "obtainGachaExtras", 4 },
				{ "obtainGachaFreebies", 5 },
				{ "userGacha", 6 },
				{ "updatedResources", 7 },
				{ "obtainCharacterAllBonuses", 8 },
				{ "obtainCharacterRepeatedBonuses", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("consumedCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainPrizes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainGachaCeilItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainGachaBonusItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainGachaExtras"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainGachaFreebies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGacha"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainCharacterAllBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainCharacterRepeatedBonuses")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserGachaResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.consumedCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaSpinObtainPrize[]>().Serialize(ref bytes, num, value.obtainPrizes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.obtainGachaCeilItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.obtainGachaBonusItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.obtainGachaExtras, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaFreebie[]>().Serialize(ref bytes, num, value.obtainGachaFreebies, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGacha>().Serialize(ref bytes, num, value.userGacha, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.GachaCharacterAllBonusObtain[]>().Serialize(ref bytes, num, value.obtainCharacterAllBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.GachaCharacterRepeatedBonusObtain[]>().Serialize(ref bytes, num, value.obtainCharacterRepeatedBonuses, formatterResolver);
		}

		public global::Sekai.UserGachaResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserGachaResponse userGachaResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userGachaResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserResource[] consumedCosts;
				global::Sekai.UserGachaSpinObtainPrize[] obtainPrizes;
				global::Sekai.UserResource[] obtainGachaCeilItems;
				global::Sekai.UserResource[] obtainGachaBonusItems;
				global::Sekai.UserResource[] obtainGachaExtras;
				global::Sekai.UserGachaFreebie[] obtainGachaFreebies;
				global::Sekai.UserGacha userGacha;
				global::Sekai.SuiteUser updatedResources;
				global::Sekai.ApiData.GachaCharacterAllBonusObtain[] obtainCharacterAllBonuses;
				global::Sekai.ApiData.GachaCharacterRepeatedBonusObtain[] obtainCharacterRepeatedBonuses;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					consumedCosts = null;
					obtainPrizes = null;
					obtainGachaCeilItems = null;
					obtainGachaBonusItems = null;
					obtainGachaExtras = null;
					obtainGachaFreebies = null;
					userGacha = null;
					updatedResources = null;
					obtainCharacterAllBonuses = null;
					obtainCharacterRepeatedBonuses = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								obtainCharacterRepeatedBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.GachaCharacterRepeatedBonusObtain[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								obtainCharacterAllBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.GachaCharacterAllBonusObtain[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								userGacha = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGacha>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								obtainGachaFreebies = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaFreebie[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								obtainGachaExtras = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								obtainGachaBonusItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								obtainGachaCeilItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								obtainPrizes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaSpinObtainPrize[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								consumedCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					consumedCosts = null;
					obtainPrizes = null;
					obtainGachaCeilItems = null;
					obtainGachaBonusItems = null;
					obtainGachaExtras = null;
					obtainGachaFreebies = null;
					userGacha = null;
					updatedResources = null;
					obtainCharacterAllBonuses = null;
					obtainCharacterRepeatedBonuses = null;
				}
				readSize = num7 - offset;
				userGachaResponse = new global::Sekai.UserGachaResponse();
				userGachaResponse.consumedCosts = consumedCosts;
				userGachaResponse.obtainPrizes = obtainPrizes;
				userGachaResponse.obtainGachaCeilItems = obtainGachaCeilItems;
				userGachaResponse.obtainGachaBonusItems = obtainGachaBonusItems;
				userGachaResponse.obtainGachaExtras = obtainGachaExtras;
				userGachaResponse.obtainGachaFreebies = obtainGachaFreebies;
				userGachaResponse.userGacha = userGacha;
				userGachaResponse.updatedResources = updatedResources;
				userGachaResponse.obtainCharacterAllBonuses = obtainCharacterAllBonuses;
				userGachaResponse.obtainCharacterRepeatedBonuses = obtainCharacterRepeatedBonuses;
			}
			return userGachaResponse;
		}
	}
}
