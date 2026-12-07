using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterCharacterArchiveVoiceFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterCharacterArchiveVoice>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCharacterArchiveVoiceFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "groupId", 1 },
				{ "gameCharacterId", 2 },
				{ "unit", 3 },
				{ "characterArchiveVoiceType", 4 },
				{ "displayPhrase", 5 },
				{ "displayPhrase2", 6 },
				{ "characterArchiveVoiceTagId", 7 },
				{ "externalId", 8 },
				{ "assetName", 9 },
				{ "isNextGrade", 10 },
				{ "displayStartAt", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoiceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayPhrase"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayPhrase2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoiceTagId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("externalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isNextGrade"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayStartAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterCharacterArchiveVoice value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.groupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.characterArchiveVoiceType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.displayPhrase, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.displayPhrase2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterArchiveVoiceTagId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.externalId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isNextGrade);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.displayStartAt);
		}

		public global::Sekai.ApiData.MasterCharacterArchiveVoice Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterCharacterArchiveVoice masterCharacterArchiveVoice;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCharacterArchiveVoice = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int groupId;
				int gameCharacterId;
				string unit;
				string characterArchiveVoiceType;
				string displayPhrase;
				string displayPhrase2;
				int characterArchiveVoiceTagId;
				int externalId;
				string assetName;
				bool isNextGrade;
				long displayStartAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					groupId = 0;
					gameCharacterId = 0;
					unit = null;
					characterArchiveVoiceType = null;
					displayPhrase = null;
					displayPhrase2 = null;
					characterArchiveVoiceTagId = 0;
					externalId = 0;
					assetName = null;
					isNextGrade = false;
					displayStartAt = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 11u)
						{
							switch (value)
							{
							case 11:
								displayStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 10:
								isNextGrade = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 9:
								assetName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								externalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								characterArchiveVoiceTagId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								displayPhrase2 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								displayPhrase = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								characterArchiveVoiceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								gameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					gameCharacterId = 0;
					unit = null;
					characterArchiveVoiceType = null;
					displayPhrase = null;
					displayPhrase2 = null;
					characterArchiveVoiceTagId = 0;
					externalId = 0;
					assetName = null;
					isNextGrade = false;
					displayStartAt = 0L;
				}
				readSize = num7 - offset;
				masterCharacterArchiveVoice = new global::Sekai.ApiData.MasterCharacterArchiveVoice();
				masterCharacterArchiveVoice.id = id;
				masterCharacterArchiveVoice.groupId = groupId;
				masterCharacterArchiveVoice.gameCharacterId = gameCharacterId;
				masterCharacterArchiveVoice.unit = unit;
				masterCharacterArchiveVoice.characterArchiveVoiceType = characterArchiveVoiceType;
				masterCharacterArchiveVoice.displayPhrase = displayPhrase;
				masterCharacterArchiveVoice.displayPhrase2 = displayPhrase2;
				masterCharacterArchiveVoice.characterArchiveVoiceTagId = characterArchiveVoiceTagId;
				masterCharacterArchiveVoice.externalId = externalId;
				masterCharacterArchiveVoice.assetName = assetName;
				masterCharacterArchiveVoice.isNextGrade = isNextGrade;
				masterCharacterArchiveVoice.displayStartAt = displayStartAt;
			}
			return masterCharacterArchiveVoice;
		}
	}
}
