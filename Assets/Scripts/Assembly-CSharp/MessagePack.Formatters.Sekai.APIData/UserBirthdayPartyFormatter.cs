using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserBirthdayPartyFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserBirthdayParty>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserBirthdayPartyFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "birthdayPartyId", 1 },
				{ "deliveryTotalPoint", 2 },
				{ "droppedMysekaiMaterialCount", 3 },
				{ "obtainedMysekaiMaterialCount", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deliveryTotalPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("droppedMysekaiMaterialCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainedMysekaiMaterialCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserBirthdayParty value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.birthdayPartyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.deliveryTotalPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.droppedMysekaiMaterialCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.obtainedMysekaiMaterialCount);
		}

		public global::Sekai.ApiData.UserBirthdayParty Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserBirthdayParty userBirthdayParty;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userBirthdayParty = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				int birthdayPartyId;
				int deliveryTotalPoint;
				int droppedMysekaiMaterialCount;
				int obtainedMysekaiMaterialCount;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					userId = 0L;
					birthdayPartyId = 0;
					deliveryTotalPoint = 0;
					droppedMysekaiMaterialCount = 0;
					obtainedMysekaiMaterialCount = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								obtainedMysekaiMaterialCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								droppedMysekaiMaterialCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								deliveryTotalPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								birthdayPartyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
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
					userId = 0L;
					birthdayPartyId = 0;
					deliveryTotalPoint = 0;
					droppedMysekaiMaterialCount = 0;
					obtainedMysekaiMaterialCount = 0;
				}
				readSize = num6 - offset;
				userBirthdayParty = new global::Sekai.ApiData.UserBirthdayParty();
				userBirthdayParty.userId = userId;
				userBirthdayParty.birthdayPartyId = birthdayPartyId;
				userBirthdayParty.deliveryTotalPoint = deliveryTotalPoint;
				userBirthdayParty.droppedMysekaiMaterialCount = droppedMysekaiMaterialCount;
				userBirthdayParty.obtainedMysekaiMaterialCount = obtainedMysekaiMaterialCount;
			}
			return userBirthdayParty;
		}
	}
}
