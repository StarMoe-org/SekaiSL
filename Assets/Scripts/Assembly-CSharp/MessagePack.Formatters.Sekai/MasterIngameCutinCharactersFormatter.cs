using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterIngameCutinCharactersFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterIngameCutinCharacters>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterIngameCutinCharactersFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "priority", 1 },
				{ "assetbundleName", 2 },
				{ "gameCharacterUnitId1", 3 },
				{ "gameCharacterUnitId2", 4 },
				{ "assetbundleName1", 5 },
				{ "assetbundleName2", 6 },
				{ "ingameCutinCharacterType", 7 },
				{ "releaseConditionId", 8 },
				{ "isLotteryTarget", 9 },
				{ "firstCharacterArchiveVoiceId", 10 },
				{ "secondCharacterArchiveVoiceId", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("priority"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutinCharacterType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isLotteryTarget"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("firstCharacterArchiveVoiceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("secondCharacterArchiveVoiceId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterIngameCutinCharacters value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.priority);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId1);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId2);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName1, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName2, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ingameCutinCharacterType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isLotteryTarget);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.firstCharacterArchiveVoiceId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.secondCharacterArchiveVoiceId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterIngameCutinCharacters Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterIngameCutinCharacters masterIngameCutinCharacters;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterIngameCutinCharacters = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int priority;
				string assetbundleName;
				int gameCharacterUnitId;
				int gameCharacterUnitId2;
				string assetbundleName2;
				string assetbundleName3;
				string ingameCutinCharacterType;
				int releaseConditionId;
				bool isLotteryTarget;
				int firstCharacterArchiveVoiceId;
				int secondCharacterArchiveVoiceId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					priority = 0;
					assetbundleName = null;
					gameCharacterUnitId = 0;
					gameCharacterUnitId2 = 0;
					assetbundleName2 = null;
					assetbundleName3 = null;
					ingameCutinCharacterType = null;
					releaseConditionId = 0;
					isLotteryTarget = false;
					firstCharacterArchiveVoiceId = 0;
					secondCharacterArchiveVoiceId = 0;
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
								secondCharacterArchiveVoiceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 10:
								firstCharacterArchiveVoiceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								isLotteryTarget = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								ingameCutinCharacterType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								assetbundleName3 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								assetbundleName2 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								gameCharacterUnitId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								gameCharacterUnitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								priority = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					priority = 0;
					assetbundleName = null;
					gameCharacterUnitId = 0;
					gameCharacterUnitId2 = 0;
					assetbundleName2 = null;
					assetbundleName3 = null;
					ingameCutinCharacterType = null;
					releaseConditionId = 0;
					isLotteryTarget = false;
					firstCharacterArchiveVoiceId = 0;
					secondCharacterArchiveVoiceId = 0;
				}
				readSize = num7 - offset;
				masterIngameCutinCharacters = new global::Sekai.MasterIngameCutinCharacters();
				masterIngameCutinCharacters.id = id;
				masterIngameCutinCharacters.priority = priority;
				masterIngameCutinCharacters.assetbundleName = assetbundleName;
				masterIngameCutinCharacters.gameCharacterUnitId1 = gameCharacterUnitId;
				masterIngameCutinCharacters.gameCharacterUnitId2 = gameCharacterUnitId2;
				masterIngameCutinCharacters.assetbundleName1 = assetbundleName2;
				masterIngameCutinCharacters.assetbundleName2 = assetbundleName3;
				masterIngameCutinCharacters.ingameCutinCharacterType = ingameCutinCharacterType;
				masterIngameCutinCharacters.releaseConditionId = releaseConditionId;
				masterIngameCutinCharacters.isLotteryTarget = isLotteryTarget;
				masterIngameCutinCharacters.firstCharacterArchiveVoiceId = firstCharacterArchiveVoiceId;
				masterIngameCutinCharacters.secondCharacterArchiveVoiceId = secondCharacterArchiveVoiceId;
				masterIngameCutinCharacters.OnAfterDeserialize();
			}
			return masterIngameCutinCharacters;
		}
	}
}
