using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingCompetitionIdSearchResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingCompetitionIdSearchResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiOwnerUserId", 0 },
				{ "mysekaiHousingCompetitionId", 1 },
				{ "mysekaiOwnerUserName", 2 },
				{ "userMysekaiHousingCompetitionName", 3 },
				{ "userMysekaiHousingCompetitionWord", 4 },
				{ "thumbnailPath", 5 },
				{ "submittedAt", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiOwnerUserId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiOwnerUserName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitionName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitionWord"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnailPath"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("submittedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.mysekaiOwnerUserId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiHousingCompetitionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiOwnerUserName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userMysekaiHousingCompetitionName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userMysekaiHousingCompetitionWord, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnailPath, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.submittedAt);
		}

		public global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse userMysekaiHousingCompetitionIdSearchResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingCompetitionIdSearchResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long mysekaiOwnerUserId;
				int mysekaiHousingCompetitionId;
				string mysekaiOwnerUserName;
				string userMysekaiHousingCompetitionName;
				string userMysekaiHousingCompetitionWord;
				string thumbnailPath;
				long submittedAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiOwnerUserId = 0L;
					mysekaiHousingCompetitionId = 0;
					mysekaiOwnerUserName = null;
					userMysekaiHousingCompetitionName = null;
					userMysekaiHousingCompetitionWord = null;
					thumbnailPath = null;
					submittedAt = 0L;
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
								submittedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								thumbnailPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								userMysekaiHousingCompetitionWord = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userMysekaiHousingCompetitionName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiOwnerUserName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiHousingCompetitionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								mysekaiOwnerUserId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					mysekaiOwnerUserId = 0L;
					mysekaiHousingCompetitionId = 0;
					mysekaiOwnerUserName = null;
					userMysekaiHousingCompetitionName = null;
					userMysekaiHousingCompetitionWord = null;
					thumbnailPath = null;
					submittedAt = 0L;
				}
				readSize = num7 - offset;
				userMysekaiHousingCompetitionIdSearchResponse = new global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse();
				userMysekaiHousingCompetitionIdSearchResponse.mysekaiOwnerUserId = mysekaiOwnerUserId;
				userMysekaiHousingCompetitionIdSearchResponse.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
				userMysekaiHousingCompetitionIdSearchResponse.mysekaiOwnerUserName = mysekaiOwnerUserName;
				userMysekaiHousingCompetitionIdSearchResponse.userMysekaiHousingCompetitionName = userMysekaiHousingCompetitionName;
				userMysekaiHousingCompetitionIdSearchResponse.userMysekaiHousingCompetitionWord = userMysekaiHousingCompetitionWord;
				userMysekaiHousingCompetitionIdSearchResponse.thumbnailPath = thumbnailPath;
				userMysekaiHousingCompetitionIdSearchResponse.submittedAt = submittedAt;
			}
			return userMysekaiHousingCompetitionIdSearchResponse;
		}
	}
}
