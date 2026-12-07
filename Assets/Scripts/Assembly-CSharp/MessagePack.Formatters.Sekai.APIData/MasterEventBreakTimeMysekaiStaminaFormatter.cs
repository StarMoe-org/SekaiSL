using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterEventBreakTimeMysekaiStaminaFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterEventBreakTimeMysekaiStaminaFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventBreakTimeId", 1 },
				{ "eventBreakTimeHarvestFixtureType", 2 },
				{ "mysekaiStaminaType", 3 },
				{ "breakTimePoint", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimeHarvestFixtureType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminaType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("breakTimePoint")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventBreakTimeId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.eventBreakTimeHarvestFixtureType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiStaminaType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.breakTimePoint);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina masterEventBreakTimeMysekaiStamina;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterEventBreakTimeMysekaiStamina = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int eventBreakTimeId;
				string eventBreakTimeHarvestFixtureType;
				string mysekaiStaminaType;
				int breakTimePoint;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					eventBreakTimeId = 0;
					eventBreakTimeHarvestFixtureType = null;
					mysekaiStaminaType = null;
					breakTimePoint = 0;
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
								breakTimePoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								mysekaiStaminaType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								eventBreakTimeHarvestFixtureType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								eventBreakTimeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					eventBreakTimeId = 0;
					eventBreakTimeHarvestFixtureType = null;
					mysekaiStaminaType = null;
					breakTimePoint = 0;
				}
				readSize = num7 - offset;
				masterEventBreakTimeMysekaiStamina = new global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina();
				masterEventBreakTimeMysekaiStamina.id = id;
				masterEventBreakTimeMysekaiStamina.eventBreakTimeId = eventBreakTimeId;
				masterEventBreakTimeMysekaiStamina.eventBreakTimeHarvestFixtureType = eventBreakTimeHarvestFixtureType;
				masterEventBreakTimeMysekaiStamina.mysekaiStaminaType = mysekaiStaminaType;
				masterEventBreakTimeMysekaiStamina.breakTimePoint = breakTimePoint;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterEventBreakTimeMysekaiStamina).OnAfterDeserialize();
			}
			return masterEventBreakTimeMysekaiStamina;
		}
	}
}
