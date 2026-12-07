using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterGameCharacterFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterGameCharacter>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterGameCharacterFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "resourceId", 1 },
				{ "firstName", 2 },
				{ "givenName", 3 },
				{ "firstNameEnglish", 4 },
				{ "givenNameEnglish", 5 },
				{ "ruby", 6 },
				{ "gender", 7 },
				{ "height", 8 },
				{ "live2dHeightAdjustment", 9 },
				{ "figure", 10 },
				{ "breastSize", 11 },
				{ "unit", 12 },
				{ "supportUnitType", 13 }
			};
			____stringByteKeys = new byte[14][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("firstName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("givenName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("firstNameEnglish"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("givenNameEnglish"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ruby"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gender"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("height"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("live2dHeightAdjustment"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("figure"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("breastSize"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("supportUnitType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterGameCharacter value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 14) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.firstName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.givenName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.firstNameEnglish, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.givenNameEnglish, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ruby, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gender, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.height);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.live2dHeightAdjustment);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.figure, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.breastSize, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.supportUnitType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterGameCharacter Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterGameCharacter masterGameCharacter;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterGameCharacter = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int resourceId;
				string firstName;
				string givenName;
				string firstNameEnglish;
				string givenNameEnglish;
				string ruby;
				string gender;
				float height;
				float live2dHeightAdjustment;
				string figure;
				string breastSize;
				string unit;
				string supportUnitType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					resourceId = 0;
					firstName = null;
					givenName = null;
					firstNameEnglish = null;
					givenNameEnglish = null;
					ruby = null;
					gender = null;
					height = 0f;
					live2dHeightAdjustment = 0f;
					figure = null;
					breastSize = null;
					unit = null;
					supportUnitType = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 13u)
						{
							switch (value)
							{
							case 13:
								supportUnitType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								breastSize = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								figure = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								live2dHeightAdjustment = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 8:
								height = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 7:
								gender = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								ruby = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								givenNameEnglish = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								firstNameEnglish = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								givenName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								firstName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								resourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					resourceId = 0;
					firstName = null;
					givenName = null;
					firstNameEnglish = null;
					givenNameEnglish = null;
					ruby = null;
					gender = null;
					height = 0f;
					live2dHeightAdjustment = 0f;
					figure = null;
					breastSize = null;
					unit = null;
					supportUnitType = null;
				}
				readSize = num7 - offset;
				masterGameCharacter = new global::Sekai.MasterGameCharacter();
				masterGameCharacter.id = id;
				masterGameCharacter.resourceId = resourceId;
				masterGameCharacter.firstName = firstName;
				masterGameCharacter.givenName = givenName;
				masterGameCharacter.firstNameEnglish = firstNameEnglish;
				masterGameCharacter.givenNameEnglish = givenNameEnglish;
				masterGameCharacter.ruby = ruby;
				masterGameCharacter.gender = gender;
				masterGameCharacter.height = height;
				masterGameCharacter.live2dHeightAdjustment = live2dHeightAdjustment;
				masterGameCharacter.figure = figure;
				masterGameCharacter.breastSize = breastSize;
				masterGameCharacter.unit = unit;
				masterGameCharacter.supportUnitType = supportUnitType;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterGameCharacter).OnAfterDeserialize();
			}
			return masterGameCharacter;
		}
	}
}
