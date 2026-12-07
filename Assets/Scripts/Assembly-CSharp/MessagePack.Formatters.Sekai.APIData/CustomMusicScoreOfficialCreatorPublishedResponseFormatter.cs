using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class CustomMusicScoreOfficialCreatorPublishedResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public CustomMusicScoreOfficialCreatorPublishedResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "customMusicScoreId", 0 },
				{ "reviewCount", 1 },
				{ "playCount", 2 },
				{ "fullComboRate", 3 },
				{ "customMusicScoreSearchSortValue", 4 },
				{ "playResult", 5 },
				{ "isReviewed", 6 },
				{ "isReviewAllowed", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("reviewCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fullComboRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreSearchSortValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isReviewed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isReviewAllowed")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.customMusicScoreId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.reviewCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.fullComboRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.customMusicScoreSearchSortValue);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.playResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isReviewed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isReviewAllowed);
		}

		public global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse customMusicScoreOfficialCreatorPublishedResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				customMusicScoreOfficialCreatorPublishedResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string customMusicScoreId;
				float fullComboRate;
				float customMusicScoreSearchSortValue;
				int reviewCount;
				int playCount;
				string playResult;
				bool isReviewed;
				bool isReviewAllowed;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					customMusicScoreId = null;
					fullComboRate = 0f;
					customMusicScoreSearchSortValue = 0f;
					reviewCount = 0;
					playCount = 0;
					playResult = null;
					isReviewed = false;
					isReviewAllowed = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								isReviewAllowed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 6:
								isReviewed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 5:
								playResult = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								customMusicScoreSearchSortValue = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 3:
								fullComboRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 2:
								playCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								reviewCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								customMusicScoreId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					customMusicScoreId = null;
					fullComboRate = 0f;
					customMusicScoreSearchSortValue = 0f;
					reviewCount = 0;
					playCount = 0;
					playResult = null;
					isReviewed = false;
					isReviewAllowed = false;
				}
				readSize = num7 - offset;
				customMusicScoreOfficialCreatorPublishedResponse = new global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse();
				customMusicScoreOfficialCreatorPublishedResponse.customMusicScoreId = customMusicScoreId;
				customMusicScoreOfficialCreatorPublishedResponse.fullComboRate = fullComboRate;
				customMusicScoreOfficialCreatorPublishedResponse.customMusicScoreSearchSortValue = customMusicScoreSearchSortValue;
				customMusicScoreOfficialCreatorPublishedResponse.reviewCount = reviewCount;
				customMusicScoreOfficialCreatorPublishedResponse.playCount = playCount;
				customMusicScoreOfficialCreatorPublishedResponse.playResult = playResult;
				customMusicScoreOfficialCreatorPublishedResponse.isReviewed = isReviewed;
				customMusicScoreOfficialCreatorPublishedResponse.isReviewAllowed = isReviewAllowed;
			}
			return customMusicScoreOfficialCreatorPublishedResponse;
		}
	}
}
