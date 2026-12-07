using System;
using System.Collections.Generic;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiFixtureFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiFixture>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiFixtureFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiFixtureType", 1 },
				{ "name", 2 },
				{ "pronunciation", 3 },
				{ "flavorText", 4 },
				{ "seq", 5 },
				{ "gridSize", 6 },
				{ "colorCode", 7 },
				{ "mysekaiFixtureMainGenreId", 8 },
				{ "mysekaiFixtureSubGenreId", 9 },
				{ "mysekaiFixtureHandleType", 10 },
				{ "mysekaiSettableSiteType", 11 },
				{ "mysekaiSettableLayoutType", 12 },
				{ "mysekaiFixturePutType", 13 },
				{ "mysekaiFixtureAnotherColors", 14 },
				{ "mysekaiFixtureGameCharacterGroupPerformanceBonusId", 15 },
				{ "mysekaiFixturePutSoundId", 16 },
				{ "mysekaiFixtureFootstepId", 17 },
				{ "mysekaiFixtureTagGroup", 18 },
				{ "isAssembled", 19 },
				{ "isDisassembled", 20 },
				{ "mysekaiFixturePlayerActionType", 21 },
				{ "isGameCharacterAction", 22 },
				{ "assetbundleName", 23 },
				{ "firstPutCost", 24 },
				{ "secondPutCost", 25 }
			};
			____stringByteKeys = new byte[26][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("pronunciation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("flavorText"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gridSize"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorCode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureMainGenreId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureSubGenreId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureHandleType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSettableSiteType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSettableLayoutType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureAnotherColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureGameCharacterGroupPerformanceBonusId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutSoundId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureFootstepId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagGroup"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isAssembled"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDisassembled"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlayerActionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isGameCharacterAction"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("firstPutCost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("secondPutCost")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiFixture value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 26) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiFixtureType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.pronunciation, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.flavorText, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixture.MasterGridSize>().Serialize(ref bytes, num, value.gridSize, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.colorCode, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureMainGenreId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureSubGenreId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiFixtureHandleType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiSettableSiteType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiSettableLayoutType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiFixturePutType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>>().Serialize(ref bytes, num, value.mysekaiFixtureAnotherColors, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureGameCharacterGroupPerformanceBonusId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixturePutSoundId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureFootstepId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>().Serialize(ref bytes, num, value.mysekaiFixtureTagGroup, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isAssembled);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDisassembled);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiFixturePlayerActionType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isGameCharacterAction);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.firstPutCost);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.secondPutCost);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiFixture Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiFixture = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string mysekaiFixtureType;
				string name;
				string pronunciation;
				string flavorText;
				int seq;
				global::Sekai.ApiData.MasterMysekaiFixture.MasterGridSize gridSize;
				string colorCode;
				int mysekaiFixtureMainGenreId;
				int mysekaiFixtureSubGenreId;
				string mysekaiFixtureHandleType;
				string mysekaiSettableSiteType;
				string mysekaiSettableLayoutType;
				string mysekaiFixturePutType;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor> mysekaiFixtureAnotherColors;
				int mysekaiFixtureGameCharacterGroupPerformanceBonusId;
				int mysekaiFixturePutSoundId;
				int mysekaiFixtureFootstepId;
				global::Sekai.ApiData.MasterMysekaiFixtureTagGroup mysekaiFixtureTagGroup;
				bool isAssembled;
				bool isDisassembled;
				string mysekaiFixturePlayerActionType;
				bool isGameCharacterAction;
				string assetbundleName;
				int firstPutCost;
				int secondPutCost;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiFixtureType = null;
					name = null;
					pronunciation = null;
					flavorText = null;
					seq = 0;
					gridSize = null;
					colorCode = null;
					mysekaiFixtureMainGenreId = 0;
					mysekaiFixtureSubGenreId = 0;
					mysekaiFixtureHandleType = null;
					mysekaiSettableSiteType = null;
					mysekaiSettableLayoutType = null;
					mysekaiFixturePutType = null;
					mysekaiFixtureAnotherColors = null;
					mysekaiFixtureGameCharacterGroupPerformanceBonusId = 0;
					mysekaiFixturePutSoundId = 0;
					mysekaiFixtureFootstepId = 0;
					mysekaiFixtureTagGroup = null;
					isAssembled = false;
					isDisassembled = false;
					mysekaiFixturePlayerActionType = null;
					isGameCharacterAction = false;
					assetbundleName = null;
					firstPutCost = 0;
					secondPutCost = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 25u)
						{
							switch (value)
							{
							case 25:
								secondPutCost = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 24:
								firstPutCost = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 23:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 22:
								isGameCharacterAction = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 21:
								mysekaiFixturePlayerActionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 20:
								isDisassembled = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 19:
								isAssembled = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 18:
								mysekaiFixtureTagGroup = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 17:
								mysekaiFixtureFootstepId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 16:
								mysekaiFixturePutSoundId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 15:
								mysekaiFixtureGameCharacterGroupPerformanceBonusId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 14:
								mysekaiFixtureAnotherColors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 13:
								mysekaiFixturePutType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								mysekaiSettableLayoutType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								mysekaiSettableSiteType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								mysekaiFixtureHandleType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								mysekaiFixtureSubGenreId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								mysekaiFixtureMainGenreId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								colorCode = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								gridSize = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixture.MasterGridSize>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								flavorText = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								pronunciation = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiFixtureType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiFixtureType = null;
					name = null;
					pronunciation = null;
					flavorText = null;
					seq = 0;
					gridSize = null;
					colorCode = null;
					mysekaiFixtureMainGenreId = 0;
					mysekaiFixtureSubGenreId = 0;
					mysekaiFixtureHandleType = null;
					mysekaiSettableSiteType = null;
					mysekaiSettableLayoutType = null;
					mysekaiFixturePutType = null;
					mysekaiFixtureAnotherColors = null;
					mysekaiFixtureGameCharacterGroupPerformanceBonusId = 0;
					mysekaiFixturePutSoundId = 0;
					mysekaiFixtureFootstepId = 0;
					mysekaiFixtureTagGroup = null;
					isAssembled = false;
					isDisassembled = false;
					mysekaiFixturePlayerActionType = null;
					isGameCharacterAction = false;
					assetbundleName = null;
					firstPutCost = 0;
					secondPutCost = 0;
				}
				readSize = num7 - offset;
				masterMysekaiFixture = new global::Sekai.ApiData.MasterMysekaiFixture();
				masterMysekaiFixture.id = id;
				masterMysekaiFixture.mysekaiFixtureType = mysekaiFixtureType;
				masterMysekaiFixture.name = name;
				masterMysekaiFixture.pronunciation = pronunciation;
				masterMysekaiFixture.flavorText = flavorText;
				masterMysekaiFixture.seq = seq;
				masterMysekaiFixture.gridSize = gridSize;
				masterMysekaiFixture.colorCode = colorCode;
				masterMysekaiFixture.mysekaiFixtureMainGenreId = mysekaiFixtureMainGenreId;
				masterMysekaiFixture.mysekaiFixtureSubGenreId = mysekaiFixtureSubGenreId;
				masterMysekaiFixture.mysekaiFixtureHandleType = mysekaiFixtureHandleType;
				masterMysekaiFixture.mysekaiSettableSiteType = mysekaiSettableSiteType;
				masterMysekaiFixture.mysekaiSettableLayoutType = mysekaiSettableLayoutType;
				masterMysekaiFixture.mysekaiFixturePutType = mysekaiFixturePutType;
				masterMysekaiFixture.mysekaiFixtureAnotherColors = mysekaiFixtureAnotherColors;
				masterMysekaiFixture.mysekaiFixtureGameCharacterGroupPerformanceBonusId = mysekaiFixtureGameCharacterGroupPerformanceBonusId;
				masterMysekaiFixture.mysekaiFixturePutSoundId = mysekaiFixturePutSoundId;
				masterMysekaiFixture.mysekaiFixtureFootstepId = mysekaiFixtureFootstepId;
				masterMysekaiFixture.mysekaiFixtureTagGroup = mysekaiFixtureTagGroup;
				masterMysekaiFixture.isAssembled = isAssembled;
				masterMysekaiFixture.isDisassembled = isDisassembled;
				masterMysekaiFixture.mysekaiFixturePlayerActionType = mysekaiFixturePlayerActionType;
				masterMysekaiFixture.isGameCharacterAction = isGameCharacterAction;
				masterMysekaiFixture.assetbundleName = assetbundleName;
				masterMysekaiFixture.firstPutCost = firstPutCost;
				masterMysekaiFixture.secondPutCost = secondPutCost;
				masterMysekaiFixture.OnAfterDeserialize();
			}
			return masterMysekaiFixture;
		}
	}
}
