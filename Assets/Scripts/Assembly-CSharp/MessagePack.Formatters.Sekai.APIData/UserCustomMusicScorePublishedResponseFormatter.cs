using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserCustomMusicScorePublishedResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCustomMusicScorePublishedResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userCustomMusicScoreInfoJson", 0 },
				{ "userCustomMusicScoreId", 1 },
				{ "userId", 2 },
				{ "userName", 3 },
				{ "musicId", 4 },
				{ "customMusicScoreTags", 5 },
				{ "musicDifficultyType", 6 },
				{ "playLevel", 7 },
				{ "description", 8 },
				{ "isDerivativeAllowed", 9 },
				{ "previewStartTimeSec", 10 },
				{ "publishedAt", 11 },
				{ "reviewCount", 12 },
				{ "playCount", 13 },
				{ "fullComboRate", 14 },
				{ "customMusicScoreSearchSortValue", 15 },
				{ "playResult", 16 },
				{ "isReviewed", 17 },
				{ "isReviewAllowed", 18 }
			};
			____stringByteKeys = new byte[19][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreInfoJson"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDerivativeAllowed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("previewStartTimeSec"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("publishedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("reviewCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fullComboRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreSearchSortValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isReviewed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isReviewAllowed")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 19) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserCustomMusicScoreInfo>().Serialize(ref bytes, num, value.userCustomMusicScoreInfoJson, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userCustomMusicScoreId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.customMusicScoreTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicDifficultyType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDerivativeAllowed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.previewStartTimeSec);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.publishedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.reviewCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.fullComboRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.customMusicScoreSearchSortValue);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.playResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isReviewed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isReviewAllowed);
		}

		public global::Sekai.ApiData.UserCustomMusicScorePublishedResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublishedResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCustomMusicScorePublishedResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.UserCustomMusicScoreInfo userCustomMusicScoreInfoJson;
				string userCustomMusicScoreId;
				long userId;
				string userName;
				int musicId;
				global::System.Collections.Generic.List<int> customMusicScoreTags;
				string musicDifficultyType;
				int playLevel;
				string description;
				long publishedAt;
				float previewStartTimeSec;
				int reviewCount;
				int playCount;
				float fullComboRate;
				float customMusicScoreSearchSortValue;
				bool isDerivativeAllowed;
				string playResult;
				bool isReviewed;
				bool isReviewAllowed;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userCustomMusicScoreInfoJson = null;
					userCustomMusicScoreId = null;
					userId = 0L;
					userName = null;
					musicId = 0;
					customMusicScoreTags = null;
					musicDifficultyType = null;
					playLevel = 0;
					description = null;
					publishedAt = 0L;
					previewStartTimeSec = 0f;
					reviewCount = 0;
					playCount = 0;
					fullComboRate = 0f;
					customMusicScoreSearchSortValue = 0f;
					isDerivativeAllowed = false;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 18u)
						{
							switch (value)
							{
							case 18:
								isReviewAllowed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 17:
								isReviewed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 16:
								playResult = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 15:
								customMusicScoreSearchSortValue = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 14:
								fullComboRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 13:
								playCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 12:
								reviewCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 11:
								publishedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 10:
								previewStartTimeSec = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 9:
								isDerivativeAllowed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								playLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								musicDifficultyType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								customMusicScoreTags = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								userName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								userCustomMusicScoreId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								userCustomMusicScoreInfoJson = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserCustomMusicScoreInfo>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userCustomMusicScoreInfoJson = null;
					userCustomMusicScoreId = null;
					userId = 0L;
					userName = null;
					musicId = 0;
					customMusicScoreTags = null;
					musicDifficultyType = null;
					playLevel = 0;
					description = null;
					publishedAt = 0L;
					previewStartTimeSec = 0f;
					reviewCount = 0;
					playCount = 0;
					fullComboRate = 0f;
					customMusicScoreSearchSortValue = 0f;
					isDerivativeAllowed = false;
					playResult = null;
					isReviewed = false;
					isReviewAllowed = false;
				}
				readSize = num7 - offset;
				userCustomMusicScorePublishedResponse = new global::Sekai.ApiData.UserCustomMusicScorePublishedResponse();
				userCustomMusicScorePublishedResponse.userCustomMusicScoreInfoJson = userCustomMusicScoreInfoJson;
				userCustomMusicScorePublishedResponse.userCustomMusicScoreId = userCustomMusicScoreId;
				userCustomMusicScorePublishedResponse.userId = userId;
				userCustomMusicScorePublishedResponse.userName = userName;
				userCustomMusicScorePublishedResponse.musicId = musicId;
				userCustomMusicScorePublishedResponse.customMusicScoreTags = customMusicScoreTags;
				userCustomMusicScorePublishedResponse.musicDifficultyType = musicDifficultyType;
				userCustomMusicScorePublishedResponse.playLevel = playLevel;
				userCustomMusicScorePublishedResponse.description = description;
				userCustomMusicScorePublishedResponse.publishedAt = publishedAt;
				userCustomMusicScorePublishedResponse.previewStartTimeSec = previewStartTimeSec;
				userCustomMusicScorePublishedResponse.reviewCount = reviewCount;
				userCustomMusicScorePublishedResponse.playCount = playCount;
				userCustomMusicScorePublishedResponse.fullComboRate = fullComboRate;
				userCustomMusicScorePublishedResponse.customMusicScoreSearchSortValue = customMusicScoreSearchSortValue;
				userCustomMusicScorePublishedResponse.isDerivativeAllowed = isDerivativeAllowed;
				userCustomMusicScorePublishedResponse.playResult = playResult;
				userCustomMusicScorePublishedResponse.isReviewed = isReviewed;
				userCustomMusicScorePublishedResponse.isReviewAllowed = isReviewAllowed;
			}
			return userCustomMusicScorePublishedResponse;
		}
	}
}
