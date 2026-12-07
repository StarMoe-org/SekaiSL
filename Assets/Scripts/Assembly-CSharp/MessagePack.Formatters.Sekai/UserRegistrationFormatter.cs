using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserRegistrationFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserRegistration>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserRegistrationFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "signature", 1 },
				{ "platform", 2 },
				{ "deviceModel", 3 },
				{ "operatingSystem", 4 },
				{ "registeredAt", 5 },
				{ "yearOfBirth", 6 },
				{ "monthOfBirth", 7 },
				{ "dayOfBirth", 8 },
				{ "age", 9 },
				{ "billableLimitAgeType", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("signature"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("platform"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deviceModel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("operatingSystem"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("registeredAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("yearOfBirth"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("monthOfBirth"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dayOfBirth"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("age"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billableLimitAgeType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserRegistration value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.signature, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.platform, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.deviceModel, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.operatingSystem, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.registeredAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.yearOfBirth);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.monthOfBirth);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.dayOfBirth);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.age);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.billableLimitAgeType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserRegistration Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserRegistration userRegistration;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userRegistration = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				string signature;
				string platform;
				string deviceModel;
				string operatingSystem;
				ulong registeredAt;
				int yearOfBirth;
				int monthOfBirth;
				int dayOfBirth;
				int age;
				string billableLimitAgeType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = 0L;
					signature = null;
					platform = null;
					deviceModel = null;
					operatingSystem = null;
					registeredAt = 0uL;
					yearOfBirth = 0;
					monthOfBirth = 0;
					dayOfBirth = 0;
					age = 0;
					billableLimitAgeType = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								billableLimitAgeType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								age = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								dayOfBirth = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								monthOfBirth = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								yearOfBirth = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								registeredAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								operatingSystem = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								deviceModel = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								platform = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								signature = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					userId = 0L;
					signature = null;
					platform = null;
					deviceModel = null;
					operatingSystem = null;
					registeredAt = 0uL;
					yearOfBirth = 0;
					monthOfBirth = 0;
					dayOfBirth = 0;
					age = 0;
					billableLimitAgeType = null;
				}
				readSize = num7 - offset;
				userRegistration = new global::Sekai.UserRegistration();
				userRegistration.userId = userId;
				userRegistration.signature = signature;
				userRegistration.platform = platform;
				userRegistration.deviceModel = deviceModel;
				userRegistration.operatingSystem = operatingSystem;
				userRegistration.registeredAt = registeredAt;
				userRegistration.yearOfBirth = yearOfBirth;
				userRegistration.monthOfBirth = monthOfBirth;
				userRegistration.dayOfBirth = dayOfBirth;
				userRegistration.age = age;
				userRegistration.billableLimitAgeType = billableLimitAgeType;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userRegistration).OnAfterDeserialize();
			}
			return userRegistration;
		}
	}
}
