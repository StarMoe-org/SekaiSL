using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiHousingCompetitionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiHousingCompetition>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiHousingCompetitionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "name", 1 },
				{ "description", 2 },
				{ "submitStartAt", 3 },
				{ "reviewStartAt", 4 },
				{ "submitEndAt", 5 },
				{ "aggregateAt", 6 },
				{ "backgroundImageAssetbundleFileName", 7 },
				{ "backNumberAccentColorCode", 8 },
				{ "mysekaiHousingCompetitionReviewRankId", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("submitStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("reviewStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("submitEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("aggregateAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("backgroundImageAssetbundleFileName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("backNumberAccentColorCode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionReviewRankId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiHousingCompetition value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.submitStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.reviewStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.submitEndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.aggregateAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.backgroundImageAssetbundleFileName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.backNumberAccentColorCode, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiHousingCompetitionReviewRankId);
		}

		public global::Sekai.ApiData.MasterMysekaiHousingCompetition Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiHousingCompetition masterMysekaiHousingCompetition;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiHousingCompetition = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string name;
				string description;
				long submitStartAt;
				long reviewStartAt;
				long submitEndAt;
				long aggregateAt;
				string backgroundImageAssetbundleFileName;
				string backNumberAccentColorCode;
				int mysekaiHousingCompetitionReviewRankId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					name = null;
					description = null;
					submitStartAt = 0L;
					reviewStartAt = 0L;
					submitEndAt = 0L;
					aggregateAt = 0L;
					backgroundImageAssetbundleFileName = null;
					backNumberAccentColorCode = null;
					mysekaiHousingCompetitionReviewRankId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								mysekaiHousingCompetitionReviewRankId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								backNumberAccentColorCode = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								backgroundImageAssetbundleFileName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								aggregateAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								submitEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								reviewStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								submitStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					name = null;
					description = null;
					submitStartAt = 0L;
					reviewStartAt = 0L;
					submitEndAt = 0L;
					aggregateAt = 0L;
					backgroundImageAssetbundleFileName = null;
					backNumberAccentColorCode = null;
					mysekaiHousingCompetitionReviewRankId = 0;
				}
				readSize = num7 - offset;
				masterMysekaiHousingCompetition = new global::Sekai.ApiData.MasterMysekaiHousingCompetition();
				masterMysekaiHousingCompetition.id = id;
				masterMysekaiHousingCompetition.name = name;
				masterMysekaiHousingCompetition.description = description;
				masterMysekaiHousingCompetition.submitStartAt = submitStartAt;
				masterMysekaiHousingCompetition.reviewStartAt = reviewStartAt;
				masterMysekaiHousingCompetition.submitEndAt = submitEndAt;
				masterMysekaiHousingCompetition.aggregateAt = aggregateAt;
				masterMysekaiHousingCompetition.backgroundImageAssetbundleFileName = backgroundImageAssetbundleFileName;
				masterMysekaiHousingCompetition.backNumberAccentColorCode = backNumberAccentColorCode;
				masterMysekaiHousingCompetition.mysekaiHousingCompetitionReviewRankId = mysekaiHousingCompetitionReviewRankId;
			}
			return masterMysekaiHousingCompetition;
		}
	}
}
