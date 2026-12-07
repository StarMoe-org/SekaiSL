using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterSubGameCharacterPenlightColorFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterSubGameCharacterPenlightColorFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "groupId", 1 },
				{ "penlightColorDisplayPositionType", 2 },
				{ "penlightColorDisplayPositionTypeId", 3 },
				{ "seq", 4 },
				{ "uiColorCode", 5 },
				{ "penlightColorCode", 6 },
				{ "character2dId", 7 },
				{ "assetbundleName", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightColorDisplayPositionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightColorDisplayPositionTypeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("uiColorCode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightColorCode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character2dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterSubGameCharacterPenlightColor value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.groupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.penlightColorDisplayPositionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.penlightColorDisplayPositionTypeId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.uiColorCode, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.penlightColorCode, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.character2dId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
		}

		public global::Sekai.ApiData.MasterSubGameCharacterPenlightColor Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor masterSubGameCharacterPenlightColor;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterSubGameCharacterPenlightColor = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int groupId;
				string penlightColorDisplayPositionType;
				int penlightColorDisplayPositionTypeId;
				int seq;
				string uiColorCode;
				string penlightColorCode;
				int character2dId;
				string assetbundleName;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					groupId = 0;
					penlightColorDisplayPositionType = null;
					penlightColorDisplayPositionTypeId = 0;
					seq = 0;
					uiColorCode = null;
					penlightColorCode = null;
					character2dId = 0;
					assetbundleName = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								character2dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								penlightColorCode = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								uiColorCode = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								penlightColorDisplayPositionTypeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								penlightColorDisplayPositionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								groupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					groupId = 0;
					penlightColorDisplayPositionType = null;
					penlightColorDisplayPositionTypeId = 0;
					seq = 0;
					uiColorCode = null;
					penlightColorCode = null;
					character2dId = 0;
					assetbundleName = null;
				}
				readSize = num7 - offset;
				masterSubGameCharacterPenlightColor = new global::Sekai.ApiData.MasterSubGameCharacterPenlightColor();
				masterSubGameCharacterPenlightColor.id = id;
				masterSubGameCharacterPenlightColor.groupId = groupId;
				masterSubGameCharacterPenlightColor.penlightColorDisplayPositionType = penlightColorDisplayPositionType;
				masterSubGameCharacterPenlightColor.penlightColorDisplayPositionTypeId = penlightColorDisplayPositionTypeId;
				masterSubGameCharacterPenlightColor.seq = seq;
				masterSubGameCharacterPenlightColor.uiColorCode = uiColorCode;
				masterSubGameCharacterPenlightColor.penlightColorCode = penlightColorCode;
				masterSubGameCharacterPenlightColor.character2dId = character2dId;
				masterSubGameCharacterPenlightColor.assetbundleName = assetbundleName;
			}
			return masterSubGameCharacterPenlightColor;
		}
	}
}
