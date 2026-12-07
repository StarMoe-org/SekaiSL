using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterSkillEffectFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterSkillEffect>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterSkillEffectFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "skillEffectType", 1 },
				{ "shortDescription", 2 },
				{ "description", 3 },
				{ "activateNotesJudgmentType", 4 },
				{ "activateLife", 5 },
				{ "conditionType", 6 },
				{ "skillEffectDetails", 7 },
				{ "skillEnhance", 8 },
				{ "activateCharacterRank", 9 },
				{ "activateUnitCount", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillEffectType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shortDescription"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateNotesJudgmentType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateLife"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("conditionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillEffectDetails"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillEnhance"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateCharacterRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("activateUnitCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterSkillEffect value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.skillEffectType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.shortDescription, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.activateNotesJudgmentType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.activateLife);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.conditionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillEffectDetail[]>().Serialize(ref bytes, num, value.skillEffectDetails, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillEnhance>().Serialize(ref bytes, num, value.skillEnhance, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.activateCharacterRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.activateUnitCount);
		}

		public global::Sekai.MasterSkillEffect Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterSkillEffect masterSkillEffect;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterSkillEffect = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string skillEffectType;
				string shortDescription;
				string description;
				string activateNotesJudgmentType;
				int activateLife;
				string conditionType;
				global::Sekai.MasterSkillEffectDetail[] skillEffectDetails;
				global::Sekai.MasterSkillEnhance skillEnhance;
				int activateCharacterRank;
				int activateUnitCount;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					skillEffectType = null;
					shortDescription = null;
					description = null;
					activateNotesJudgmentType = null;
					activateLife = 0;
					conditionType = null;
					skillEffectDetails = null;
					skillEnhance = null;
					activateCharacterRank = 0;
					activateUnitCount = 0;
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
								activateUnitCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								activateCharacterRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								skillEnhance = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillEnhance>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								skillEffectDetails = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillEffectDetail[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								conditionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								activateLife = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								activateNotesJudgmentType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								shortDescription = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								skillEffectType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					skillEffectType = null;
					shortDescription = null;
					description = null;
					activateNotesJudgmentType = null;
					activateLife = 0;
					conditionType = null;
					skillEffectDetails = null;
					skillEnhance = null;
					activateCharacterRank = 0;
					activateUnitCount = 0;
				}
				readSize = num7 - offset;
				masterSkillEffect = new global::Sekai.MasterSkillEffect();
				masterSkillEffect.id = id;
				masterSkillEffect.skillEffectType = skillEffectType;
				masterSkillEffect.shortDescription = shortDescription;
				masterSkillEffect.description = description;
				masterSkillEffect.activateNotesJudgmentType = activateNotesJudgmentType;
				masterSkillEffect.activateLife = activateLife;
				masterSkillEffect.conditionType = conditionType;
				masterSkillEffect.skillEffectDetails = skillEffectDetails;
				masterSkillEffect.skillEnhance = skillEnhance;
				masterSkillEffect.activateCharacterRank = activateCharacterRank;
				masterSkillEffect.activateUnitCount = activateUnitCount;
			}
			return masterSkillEffect;
		}
	}
}
