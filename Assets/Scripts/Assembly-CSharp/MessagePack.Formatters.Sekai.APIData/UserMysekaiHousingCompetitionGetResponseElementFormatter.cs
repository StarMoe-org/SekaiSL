using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingCompetitionGetResponseElementFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingCompetitionGetResponseElementFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiHousingCompetitionId", 0 },
				{ "isDisplayable", 1 },
				{ "mysekaiHousingCompetitionTabType", 2 },
				{ "mysekaiOwnerUserId", 3 },
				{ "mysekaiOwnerUserName", 4 },
				{ "userMysekaiHousingCompetitionName", 5 },
				{ "userMysekaiHousingCompetitionWord", 6 },
				{ "thumbnailPath", 7 },
				{ "submittedAt", 8 },
				{ "isReviewed", 9 },
				{ "reviewCount", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDisplayable"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionTabType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiOwnerUserId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiOwnerUserName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitionName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitionWord"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnailPath"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("submittedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isReviewed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("reviewCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiHousingCompetitionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDisplayable);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionTabType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.mysekaiOwnerUserId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiOwnerUserName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userMysekaiHousingCompetitionName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userMysekaiHousingCompetitionWord, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnailPath, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.submittedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isReviewed);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.reviewCount);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement userMysekaiHousingCompetitionGetResponseElement;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingCompetitionGetResponseElement = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiHousingCompetitionId;
				bool isDisplayable;
				string mysekaiHousingCompetitionTabType;
				long mysekaiOwnerUserId;
				string mysekaiOwnerUserName;
				string userMysekaiHousingCompetitionName;
				string userMysekaiHousingCompetitionWord;
				string thumbnailPath;
				long submittedAt;
				bool isReviewed;
				int reviewCount;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiHousingCompetitionId = 0;
					isDisplayable = false;
					mysekaiHousingCompetitionTabType = null;
					mysekaiOwnerUserId = 0L;
					mysekaiOwnerUserName = null;
					userMysekaiHousingCompetitionName = null;
					userMysekaiHousingCompetitionWord = null;
					thumbnailPath = null;
					submittedAt = 0L;
					isReviewed = false;
					reviewCount = 0;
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
								reviewCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								isReviewed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								submittedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 7:
								thumbnailPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								userMysekaiHousingCompetitionWord = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								userMysekaiHousingCompetitionName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								mysekaiOwnerUserName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								mysekaiOwnerUserId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								mysekaiHousingCompetitionTabType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								isDisplayable = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							default:
								mysekaiHousingCompetitionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiHousingCompetitionId = 0;
					isDisplayable = false;
					mysekaiHousingCompetitionTabType = null;
					mysekaiOwnerUserId = 0L;
					mysekaiOwnerUserName = null;
					userMysekaiHousingCompetitionName = null;
					userMysekaiHousingCompetitionWord = null;
					thumbnailPath = null;
					submittedAt = 0L;
					isReviewed = false;
					reviewCount = 0;
				}
				readSize = num7 - offset;
				userMysekaiHousingCompetitionGetResponseElement = new global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement();
				userMysekaiHousingCompetitionGetResponseElement.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
				userMysekaiHousingCompetitionGetResponseElement.isDisplayable = isDisplayable;
				userMysekaiHousingCompetitionGetResponseElement.mysekaiHousingCompetitionTabType = mysekaiHousingCompetitionTabType;
				userMysekaiHousingCompetitionGetResponseElement.mysekaiOwnerUserId = mysekaiOwnerUserId;
				userMysekaiHousingCompetitionGetResponseElement.mysekaiOwnerUserName = mysekaiOwnerUserName;
				userMysekaiHousingCompetitionGetResponseElement.userMysekaiHousingCompetitionName = userMysekaiHousingCompetitionName;
				userMysekaiHousingCompetitionGetResponseElement.userMysekaiHousingCompetitionWord = userMysekaiHousingCompetitionWord;
				userMysekaiHousingCompetitionGetResponseElement.thumbnailPath = thumbnailPath;
				userMysekaiHousingCompetitionGetResponseElement.submittedAt = submittedAt;
				userMysekaiHousingCompetitionGetResponseElement.isReviewed = isReviewed;
				userMysekaiHousingCompetitionGetResponseElement.reviewCount = reviewCount;
				userMysekaiHousingCompetitionGetResponseElement.OnAfterDeserialize();
			}
			return userMysekaiHousingCompetitionGetResponseElement;
		}
	}
}
