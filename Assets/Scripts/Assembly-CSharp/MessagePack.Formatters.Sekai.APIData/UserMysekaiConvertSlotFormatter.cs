using System;
using System.Collections.Generic;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiConvertSlotFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiConvertSlot>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiConvertSlotFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "slotId", 0 },
				{ "mysekaiConvertItemId", 1 },
				{ "choiceId", 2 },
				{ "convertStartAt", 3 },
				{ "onceConvertMinutes", 4 },
				{ "convertCount", 5 },
				{ "receivedProgress", 6 },
				{ "mysekaiConvertSlotStatus", 7 },
				{ "userMysekaiConvertObtainResources", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("slotId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("choiceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("onceConvertMinutes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("receivedProgress"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertSlotStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiConvertObtainResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiConvertSlot value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.slotId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiConvertItemId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.choiceId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.convertStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.onceConvertMinutes);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.convertCount);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.receivedProgress);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiConvertSlotStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiConvertObtainResource>>().Serialize(ref bytes, num, value.userMysekaiConvertObtainResources, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.UserMysekaiConvertSlot Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiConvertSlot userMysekaiConvertSlot;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiConvertSlot = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int slotId;
				int mysekaiConvertItemId;
				int choiceId;
				long convertStartAt;
				int onceConvertMinutes;
				int convertCount;
				int receivedProgress;
				string mysekaiConvertSlotStatus;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiConvertObtainResource> userMysekaiConvertObtainResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					slotId = 0;
					mysekaiConvertItemId = 0;
					choiceId = 0;
					convertStartAt = 0L;
					onceConvertMinutes = 0;
					convertCount = 0;
					receivedProgress = 0;
					mysekaiConvertSlotStatus = null;
					userMysekaiConvertObtainResources = null;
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
								userMysekaiConvertObtainResources = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiConvertObtainResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								mysekaiConvertSlotStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								receivedProgress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								convertCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								onceConvertMinutes = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								convertStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								choiceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mysekaiConvertItemId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								slotId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					slotId = 0;
					mysekaiConvertItemId = 0;
					choiceId = 0;
					convertStartAt = 0L;
					onceConvertMinutes = 0;
					convertCount = 0;
					receivedProgress = 0;
					mysekaiConvertSlotStatus = null;
					userMysekaiConvertObtainResources = null;
				}
				readSize = num7 - offset;
				userMysekaiConvertSlot = new global::Sekai.ApiData.UserMysekaiConvertSlot();
				userMysekaiConvertSlot.slotId = slotId;
				userMysekaiConvertSlot.mysekaiConvertItemId = mysekaiConvertItemId;
				userMysekaiConvertSlot.choiceId = choiceId;
				userMysekaiConvertSlot.convertStartAt = convertStartAt;
				userMysekaiConvertSlot.onceConvertMinutes = onceConvertMinutes;
				userMysekaiConvertSlot.convertCount = convertCount;
				userMysekaiConvertSlot.receivedProgress = receivedProgress;
				userMysekaiConvertSlot.mysekaiConvertSlotStatus = mysekaiConvertSlotStatus;
				userMysekaiConvertSlot.userMysekaiConvertObtainResources = userMysekaiConvertObtainResources;
				userMysekaiConvertSlot.OnAfterDeserialize();
			}
			return userMysekaiConvertSlot;
		}
	}
}
