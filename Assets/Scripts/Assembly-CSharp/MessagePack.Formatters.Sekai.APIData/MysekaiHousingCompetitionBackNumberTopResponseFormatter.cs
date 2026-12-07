using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MysekaiHousingCompetitionBackNumberTopResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiHousingCompetitionBackNumberTopResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiHousingCompetitionId", 0 },
				{ "mysekaiHousingCompetitionBackNumberStatus", 1 },
				{ "isNewArrival", 2 },
				{ "resultAnnouncedAt", 3 },
				{ "thumbnailPath", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionBackNumberStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isNewArrival"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resultAnnouncedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnailPath")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiHousingCompetitionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionBackNumberStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isNewArrival);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.resultAnnouncedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnailPath, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse mysekaiHousingCompetitionBackNumberTopResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiHousingCompetitionBackNumberTopResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiHousingCompetitionId;
				string mysekaiHousingCompetitionBackNumberStatus;
				long resultAnnouncedAt;
				bool isNewArrival;
				string thumbnailPath;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiHousingCompetitionId = 0;
					mysekaiHousingCompetitionBackNumberStatus = null;
					resultAnnouncedAt = 0L;
					isNewArrival = false;
					thumbnailPath = null;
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
								thumbnailPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								resultAnnouncedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								isNewArrival = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mysekaiHousingCompetitionBackNumberStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiHousingCompetitionBackNumberStatus = null;
					resultAnnouncedAt = 0L;
					isNewArrival = false;
					thumbnailPath = null;
				}
				readSize = num7 - offset;
				mysekaiHousingCompetitionBackNumberTopResponse = new global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse();
				mysekaiHousingCompetitionBackNumberTopResponse.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
				mysekaiHousingCompetitionBackNumberTopResponse.mysekaiHousingCompetitionBackNumberStatus = mysekaiHousingCompetitionBackNumberStatus;
				mysekaiHousingCompetitionBackNumberTopResponse.resultAnnouncedAt = resultAnnouncedAt;
				mysekaiHousingCompetitionBackNumberTopResponse.isNewArrival = isNewArrival;
				mysekaiHousingCompetitionBackNumberTopResponse.thumbnailPath = thumbnailPath;
				mysekaiHousingCompetitionBackNumberTopResponse.OnAfterDeserialize();
			}
			return mysekaiHousingCompetitionBackNumberTopResponse;
		}
	}
}
