using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterSkillEffectDetailFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterSkillEffectDetail>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterSkillEffectDetailFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "skillEffectId", 1 },
				{ "level", 2 },
				{ "activateEffectDuration", 3 },
				{ "activateEffectValueType", 4 },
				{ "activateEffectValue", 5 },
				{ "activateEffectValue2", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillEffectId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("level"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateEffectDuration"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateEffectValueType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateEffectValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateEffectValue2")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterSkillEffectDetail value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.skillEffectId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.level);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.activateEffectDuration);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.activateEffectValueType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.activateEffectValue);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.activateEffectValue2);
		}

		public global::Sekai.MasterSkillEffectDetail Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterSkillEffectDetail masterSkillEffectDetail;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterSkillEffectDetail = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float activateEffectDuration;
				int id;
				int skillEffectId;
				int level;
				string activateEffectValueType;
				int activateEffectValue;
				int activateEffectValue2;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					activateEffectDuration = 0f;
					id = 0;
					skillEffectId = 0;
					level = 0;
					activateEffectValueType = null;
					activateEffectValue = 0;
					activateEffectValue2 = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								activateEffectValue2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								activateEffectValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								activateEffectValueType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								activateEffectDuration = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 2:
								level = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								skillEffectId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					activateEffectDuration = 0f;
					id = 0;
					skillEffectId = 0;
					level = 0;
					activateEffectValueType = null;
					activateEffectValue = 0;
					activateEffectValue2 = 0;
				}
				readSize = num7 - offset;
				masterSkillEffectDetail = new global::Sekai.MasterSkillEffectDetail();
				masterSkillEffectDetail.activateEffectDuration = activateEffectDuration;
				masterSkillEffectDetail.id = id;
				masterSkillEffectDetail.skillEffectId = skillEffectId;
				masterSkillEffectDetail.level = level;
				masterSkillEffectDetail.activateEffectValueType = activateEffectValueType;
				masterSkillEffectDetail.activateEffectValue = activateEffectValue;
				masterSkillEffectDetail.activateEffectValue2 = activateEffectValue2;
			}
			return masterSkillEffectDetail;
		}
	}
}
