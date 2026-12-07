using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserMultiLiveRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserMultiLiveRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMultiLiveRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "photonRoomName", 0 },
				{ "privateFlg", 1 },
				{ "multiLiveLobbyId", 2 },
				{ "musicId", 3 },
				{ "deckId", 4 },
				{ "musicDifficultyId", 5 },
				{ "musicVocalId", 6 },
				{ "boostCount", 7 },
				{ "musicCategoryName", 8 },
				{ "privateRoomSettings", 9 },
				{ "customMusicScoreId", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("photonRoomName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("privateFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiLiveLobbyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deckId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategoryName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("privateRoomSettings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserMultiLiveRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.photonRoomName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.privateFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.multiLiveLobbyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.deckId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicDifficultyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicVocalId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.boostCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicCategoryName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPrivateRoomSettings>().Serialize(ref bytes, num, value.privateRoomSettings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.customMusicScoreId, formatterResolver);
		}

		public global::Sekai.UserMultiLiveRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserMultiLiveRequest userMultiLiveRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMultiLiveRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string photonRoomName;
				int multiLiveLobbyId;
				int musicId;
				bool privateFlg;
				int deckId;
				int musicDifficultyId;
				int musicVocalId;
				int boostCount;
				string musicCategoryName;
				global::Sekai.UserPrivateRoomSettings privateRoomSettings;
				string customMusicScoreId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					photonRoomName = null;
					multiLiveLobbyId = 0;
					musicId = 0;
					privateFlg = false;
					deckId = 0;
					musicDifficultyId = 0;
					musicVocalId = 0;
					boostCount = 0;
					musicCategoryName = null;
					privateRoomSettings = null;
					customMusicScoreId = null;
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
								customMusicScoreId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								privateRoomSettings = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPrivateRoomSettings>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								musicCategoryName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								boostCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								musicVocalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								musicDifficultyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								deckId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								multiLiveLobbyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								privateFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							default:
								photonRoomName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					photonRoomName = null;
					multiLiveLobbyId = 0;
					musicId = 0;
					privateFlg = false;
					deckId = 0;
					musicDifficultyId = 0;
					musicVocalId = 0;
					boostCount = 0;
					musicCategoryName = null;
					privateRoomSettings = null;
					customMusicScoreId = null;
				}
				readSize = num7 - offset;
				userMultiLiveRequest = new global::Sekai.UserMultiLiveRequest();
				userMultiLiveRequest.photonRoomName = photonRoomName;
				userMultiLiveRequest.multiLiveLobbyId = multiLiveLobbyId;
				userMultiLiveRequest.musicId = musicId;
				userMultiLiveRequest.privateFlg = privateFlg;
				userMultiLiveRequest.deckId = deckId;
				userMultiLiveRequest.musicDifficultyId = musicDifficultyId;
				userMultiLiveRequest.musicVocalId = musicVocalId;
				userMultiLiveRequest.boostCount = boostCount;
				userMultiLiveRequest.musicCategoryName = musicCategoryName;
				userMultiLiveRequest.privateRoomSettings = privateRoomSettings;
				userMultiLiveRequest.customMusicScoreId = customMusicScoreId;
			}
			return userMultiLiveRequest;
		}
	}
}
