using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingCompetitionSubmitRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingCompetitionSubmitRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "name", 0 },
				{ "word", 1 },
				{ "thumbnail", 2 },
				{ "mysekaiHousingCompetitionSubmissionScope", 3 },
				{ "mysekaiHarvestSiteMysekaiPhenomenaId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("word"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnail"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionSubmissionScope"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHarvestSiteMysekaiPhenomenaId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.word, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnail, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionSubmissionScope, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiHarvestSiteMysekaiPhenomenaId);
		}

		public global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest userMysekaiHousingCompetitionSubmitRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingCompetitionSubmitRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string name;
				string word;
				string thumbnail;
				string mysekaiHousingCompetitionSubmissionScope;
				int mysekaiHarvestSiteMysekaiPhenomenaId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					name = null;
					word = null;
					thumbnail = null;
					mysekaiHousingCompetitionSubmissionScope = null;
					mysekaiHarvestSiteMysekaiPhenomenaId = 0;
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
								mysekaiHarvestSiteMysekaiPhenomenaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								mysekaiHousingCompetitionSubmissionScope = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								thumbnail = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								word = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					name = null;
					word = null;
					thumbnail = null;
					mysekaiHousingCompetitionSubmissionScope = null;
					mysekaiHarvestSiteMysekaiPhenomenaId = 0;
				}
				readSize = num7 - offset;
				userMysekaiHousingCompetitionSubmitRequest = new global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest();
				userMysekaiHousingCompetitionSubmitRequest.name = name;
				userMysekaiHousingCompetitionSubmitRequest.word = word;
				userMysekaiHousingCompetitionSubmitRequest.thumbnail = thumbnail;
				userMysekaiHousingCompetitionSubmitRequest.mysekaiHousingCompetitionSubmissionScope = mysekaiHousingCompetitionSubmissionScope;
				userMysekaiHousingCompetitionSubmitRequest.mysekaiHarvestSiteMysekaiPhenomenaId = mysekaiHarvestSiteMysekaiPhenomenaId;
			}
			return userMysekaiHousingCompetitionSubmitRequest;
		}
	}
}
