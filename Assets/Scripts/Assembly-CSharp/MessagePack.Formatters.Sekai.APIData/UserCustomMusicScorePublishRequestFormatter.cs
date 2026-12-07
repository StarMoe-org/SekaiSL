using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserCustomMusicScorePublishRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserCustomMusicScorePublishRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCustomMusicScorePublishRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "musicId", 0 },
				{ "customMusicScoreTagIds", 1 },
				{ "musicDifficultyType", 2 },
				{ "playLevel", 3 },
				{ "title", 4 },
				{ "description", 5 },
				{ "userCustomMusicScoreJsonGzipBase64", 6 },
				{ "userCustomMusicScorePreviewJsonGzipBase64", 7 },
				{ "baseMusicScoreId", 8 },
				{ "isDerivativeAllowed", 9 },
				{ "previewStartTimeSec", 10 },
				{ "totalNoteCount", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreTagIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreJsonGzipBase64"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScorePreviewJsonGzipBase64"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("baseMusicScoreId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDerivativeAllowed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("previewStartTimeSec"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalNoteCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserCustomMusicScorePublishRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.customMusicScoreTagIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicDifficultyType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userCustomMusicScoreJsonGzipBase64, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userCustomMusicScorePreviewJsonGzipBase64, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.baseMusicScoreId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDerivativeAllowed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.previewStartTimeSec);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalNoteCount);
		}

		public global::Sekai.ApiData.UserCustomMusicScorePublishRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserCustomMusicScorePublishRequest userCustomMusicScorePublishRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCustomMusicScorePublishRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int musicId;
				global::System.Collections.Generic.List<int> customMusicScoreTagIds;
				string musicDifficultyType;
				int playLevel;
				string title;
				string description;
				string userCustomMusicScoreJsonGzipBase;
				string userCustomMusicScorePreviewJsonGzipBase;
				string baseMusicScoreId;
				float previewStartTimeSec;
				bool isDerivativeAllowed;
				int totalNoteCount;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					musicId = 0;
					customMusicScoreTagIds = null;
					musicDifficultyType = null;
					playLevel = 0;
					title = null;
					description = null;
					userCustomMusicScoreJsonGzipBase = null;
					userCustomMusicScorePreviewJsonGzipBase = null;
					baseMusicScoreId = null;
					previewStartTimeSec = 0f;
					isDerivativeAllowed = false;
					totalNoteCount = 0;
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
								totalNoteCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 10:
								previewStartTimeSec = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 9:
								isDerivativeAllowed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								baseMusicScoreId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								userCustomMusicScorePreviewJsonGzipBase = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								userCustomMusicScoreJsonGzipBase = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								playLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								musicDifficultyType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								customMusicScoreTagIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					musicId = 0;
					customMusicScoreTagIds = null;
					musicDifficultyType = null;
					playLevel = 0;
					title = null;
					description = null;
					userCustomMusicScoreJsonGzipBase = null;
					userCustomMusicScorePreviewJsonGzipBase = null;
					baseMusicScoreId = null;
					previewStartTimeSec = 0f;
					isDerivativeAllowed = false;
					totalNoteCount = 0;
				}
				readSize = num7 - offset;
				userCustomMusicScorePublishRequest = new global::Sekai.ApiData.UserCustomMusicScorePublishRequest();
				userCustomMusicScorePublishRequest.musicId = musicId;
				userCustomMusicScorePublishRequest.customMusicScoreTagIds = customMusicScoreTagIds;
				userCustomMusicScorePublishRequest.musicDifficultyType = musicDifficultyType;
				userCustomMusicScorePublishRequest.playLevel = playLevel;
				userCustomMusicScorePublishRequest.title = title;
				userCustomMusicScorePublishRequest.description = description;
				userCustomMusicScorePublishRequest.userCustomMusicScoreJsonGzipBase64 = userCustomMusicScoreJsonGzipBase;
				userCustomMusicScorePublishRequest.userCustomMusicScorePreviewJsonGzipBase64 = userCustomMusicScorePreviewJsonGzipBase;
				userCustomMusicScorePublishRequest.baseMusicScoreId = baseMusicScoreId;
				userCustomMusicScorePublishRequest.previewStartTimeSec = previewStartTimeSec;
				userCustomMusicScorePublishRequest.isDerivativeAllowed = isDerivativeAllowed;
				userCustomMusicScorePublishRequest.totalNoteCount = totalNoteCount;
			}
			return userCustomMusicScorePublishRequest;
		}
	}
}
