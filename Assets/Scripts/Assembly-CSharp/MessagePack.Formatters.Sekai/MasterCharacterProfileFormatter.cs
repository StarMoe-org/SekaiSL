using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterCharacterProfileFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterCharacterProfile>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCharacterProfileFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "characterId", 0 },
				{ "birthday", 1 },
				{ "height", 2 },
				{ "school", 3 },
				{ "schoolYear", 4 },
				{ "hobby", 5 },
				{ "specialSkill", 6 },
				{ "favoriteFood", 7 },
				{ "hatedFood", 8 },
				{ "weak", 9 },
				{ "introduction", 10 },
				{ "scenarioId", 11 },
				{ "characterVoice", 12 }
			};
			____stringByteKeys = new byte[13][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthday"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("height"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("school"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("schoolYear"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hobby"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSkill"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("favoriteFood"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hatedFood"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("weak"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("introduction"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scenarioId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterVoice")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterCharacterProfile value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 13) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.birthday, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.height, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.school, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.schoolYear, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.hobby, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.specialSkill, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.favoriteFood, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.hatedFood, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.weak, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.introduction, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scenarioId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.characterVoice, formatterResolver);
		}

		public global::Sekai.MasterCharacterProfile Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterCharacterProfile masterCharacterProfile;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCharacterProfile = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int characterId;
				string birthday;
				string height;
				string school;
				string schoolYear;
				string hobby;
				string specialSkill;
				string favoriteFood;
				string hatedFood;
				string weak;
				string introduction;
				string scenarioId;
				string characterVoice;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					characterId = 0;
					birthday = null;
					height = null;
					school = null;
					schoolYear = null;
					hobby = null;
					specialSkill = null;
					favoriteFood = null;
					hatedFood = null;
					weak = null;
					introduction = null;
					scenarioId = null;
					characterVoice = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 12u)
						{
							switch (value)
							{
							case 12:
								characterVoice = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								scenarioId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								introduction = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								weak = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								hatedFood = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								favoriteFood = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								specialSkill = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								hobby = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								schoolYear = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								school = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								height = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								birthday = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					characterId = 0;
					birthday = null;
					height = null;
					school = null;
					schoolYear = null;
					hobby = null;
					specialSkill = null;
					favoriteFood = null;
					hatedFood = null;
					weak = null;
					introduction = null;
					scenarioId = null;
					characterVoice = null;
				}
				readSize = num7 - offset;
				masterCharacterProfile = new global::Sekai.MasterCharacterProfile();
				masterCharacterProfile.characterId = characterId;
				masterCharacterProfile.birthday = birthday;
				masterCharacterProfile.height = height;
				masterCharacterProfile.school = school;
				masterCharacterProfile.schoolYear = schoolYear;
				masterCharacterProfile.hobby = hobby;
				masterCharacterProfile.specialSkill = specialSkill;
				masterCharacterProfile.favoriteFood = favoriteFood;
				masterCharacterProfile.hatedFood = hatedFood;
				masterCharacterProfile.weak = weak;
				masterCharacterProfile.introduction = introduction;
				masterCharacterProfile.scenarioId = scenarioId;
				masterCharacterProfile.characterVoice = characterVoice;
			}
			return masterCharacterProfile;
		}
	}
}
