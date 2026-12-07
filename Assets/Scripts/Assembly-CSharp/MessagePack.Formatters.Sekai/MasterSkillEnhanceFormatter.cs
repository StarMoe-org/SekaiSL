using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterSkillEnhanceFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterSkillEnhance>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterSkillEnhanceFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "skillEnhanceType", 1 },
				{ "activateEffectValueType", 2 },
				{ "activateEffectValue", 3 },
				{ "skillEnhanceCondition", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillEnhanceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateEffectValueType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateEffectValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillEnhanceCondition")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterSkillEnhance value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.skillEnhanceType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.activateEffectValueType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.activateEffectValue);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillEnhanceCondition>().Serialize(ref bytes, num, value.skillEnhanceCondition, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterSkillEnhance Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterSkillEnhance masterSkillEnhance;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterSkillEnhance = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string skillEnhanceType;
				string activateEffectValueType;
				int activateEffectValue;
				global::Sekai.MasterSkillEnhanceCondition skillEnhanceCondition;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					skillEnhanceType = null;
					activateEffectValueType = null;
					activateEffectValue = 0;
					skillEnhanceCondition = null;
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
								skillEnhanceCondition = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillEnhanceCondition>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								activateEffectValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								activateEffectValueType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								skillEnhanceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					skillEnhanceType = null;
					activateEffectValueType = null;
					activateEffectValue = 0;
					skillEnhanceCondition = null;
				}
				readSize = num7 - offset;
				masterSkillEnhance = new global::Sekai.MasterSkillEnhance();
				masterSkillEnhance.id = id;
				masterSkillEnhance.skillEnhanceType = skillEnhanceType;
				masterSkillEnhance.activateEffectValueType = activateEffectValueType;
				masterSkillEnhance.activateEffectValue = activateEffectValue;
				masterSkillEnhance.skillEnhanceCondition = skillEnhanceCondition;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterSkillEnhance).OnAfterDeserialize();
			}
			return masterSkillEnhance;
		}
	}
}
