using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MultiLiveRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MultiLiveRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MultiLiveRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "multiLiveLobbyId", 0 },
				{ "photonRoomName", 1 },
				{ "privateFlg", 2 },
				{ "musicId", 3 },
				{ "userId", 4 },
				{ "musicDifficultyId", 5 },
				{ "musicVocalId", 6 },
				{ "boostCount", 7 },
				{ "deckId", 8 },
				{ "userId1", 9 },
				{ "userId2", 10 },
				{ "userId3", 11 },
				{ "userId4", 12 },
				{ "userId5", 13 },
				{ "selectedMusicId1", 14 },
				{ "selectedMusicId2", 15 },
				{ "selectedMusicId3", 16 },
				{ "selectedMusicId4", 17 },
				{ "selectedMusicId5", 18 },
				{ "privateRoomSettings", 19 },
				{ "customMusicScoreId", 20 }
			};
			____stringByteKeys = new byte[21][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiLiveLobbyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("photonRoomName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("privateFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deckId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("selectedMusicId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("selectedMusicId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("selectedMusicId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("selectedMusicId4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("selectedMusicId5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("privateRoomSettings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MultiLiveRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 21) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.multiLiveLobbyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.photonRoomName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.privateFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicDifficultyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicVocalId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.boostCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.deckId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId3);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId4);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId5);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.selectedMusicId1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.selectedMusicId2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.selectedMusicId3);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.selectedMusicId4);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.selectedMusicId5);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPrivateRoomSettings>().Serialize(ref bytes, num, value.privateRoomSettings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.customMusicScoreId, formatterResolver);
		}

		public global::Sekai.MultiLiveRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MultiLiveRequest multiLiveRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				multiLiveRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int multiLiveLobbyId;
				string photonRoomName;
				int musicId;
				bool privateFlg;
				long userId;
				int musicDifficultyId;
				int musicVocalId;
				int boostCount;
				int deckId;
				long userId2;
				long userId3;
				long userId4;
				long userId5;
				long userId6;
				int selectedMusicId;
				int selectedMusicId2;
				int selectedMusicId3;
				int selectedMusicId4;
				int selectedMusicId5;
				global::Sekai.UserPrivateRoomSettings privateRoomSettings;
				string customMusicScoreId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					multiLiveLobbyId = 0;
					photonRoomName = null;
					musicId = 0;
					privateFlg = false;
					userId = 0L;
					musicDifficultyId = 0;
					musicVocalId = 0;
					boostCount = 0;
					deckId = 0;
					userId2 = 0L;
					userId3 = 0L;
					userId4 = 0L;
					userId5 = 0L;
					userId6 = 0L;
					selectedMusicId = 0;
					selectedMusicId2 = 0;
					selectedMusicId3 = 0;
					selectedMusicId4 = 0;
					selectedMusicId5 = 0;
					privateRoomSettings = null;
					customMusicScoreId = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 20u)
						{
							switch (value)
							{
							case 20:
								customMusicScoreId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 19:
								privateRoomSettings = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPrivateRoomSettings>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 18:
								selectedMusicId5 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 17:
								selectedMusicId4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 16:
								selectedMusicId3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 15:
								selectedMusicId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 14:
								selectedMusicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 13:
								userId6 = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 12:
								userId5 = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 11:
								userId4 = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 10:
								userId3 = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 9:
								userId2 = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 8:
								deckId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								privateFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								photonRoomName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								multiLiveLobbyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					multiLiveLobbyId = 0;
					photonRoomName = null;
					musicId = 0;
					privateFlg = false;
					userId = 0L;
					musicDifficultyId = 0;
					musicVocalId = 0;
					boostCount = 0;
					deckId = 0;
					userId2 = 0L;
					userId3 = 0L;
					userId4 = 0L;
					userId5 = 0L;
					userId6 = 0L;
					selectedMusicId = 0;
					selectedMusicId2 = 0;
					selectedMusicId3 = 0;
					selectedMusicId4 = 0;
					selectedMusicId5 = 0;
					privateRoomSettings = null;
					customMusicScoreId = null;
				}
				readSize = num7 - offset;
				multiLiveRequest = new global::Sekai.MultiLiveRequest();
				multiLiveRequest.multiLiveLobbyId = multiLiveLobbyId;
				multiLiveRequest.photonRoomName = photonRoomName;
				multiLiveRequest.musicId = musicId;
				multiLiveRequest.privateFlg = privateFlg;
				multiLiveRequest.userId = userId;
				multiLiveRequest.musicDifficultyId = musicDifficultyId;
				multiLiveRequest.musicVocalId = musicVocalId;
				multiLiveRequest.boostCount = boostCount;
				multiLiveRequest.deckId = deckId;
				multiLiveRequest.userId1 = userId2;
				multiLiveRequest.userId2 = userId3;
				multiLiveRequest.userId3 = userId4;
				multiLiveRequest.userId4 = userId5;
				multiLiveRequest.userId5 = userId6;
				multiLiveRequest.selectedMusicId1 = selectedMusicId;
				multiLiveRequest.selectedMusicId2 = selectedMusicId2;
				multiLiveRequest.selectedMusicId3 = selectedMusicId3;
				multiLiveRequest.selectedMusicId4 = selectedMusicId4;
				multiLiveRequest.selectedMusicId5 = selectedMusicId5;
				multiLiveRequest.privateRoomSettings = privateRoomSettings;
				multiLiveRequest.customMusicScoreId = customMusicScoreId;
			}
			return multiLiveRequest;
		}
	}
}
